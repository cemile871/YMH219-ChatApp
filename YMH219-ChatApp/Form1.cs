
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        private TcpListener? server;
        private TcpClient? client;
        private StreamReader? reader;
        private StreamWriter? writer;

        private bool serverRunning = false;

        private ConcurrentDictionary<TcpClient, StreamWriter>
            clients = new ConcurrentDictionary<TcpClient, StreamWriter>();

        private object writeLock = new object();

        private TextBox txtPort = new TextBox();
        private TextBox txtUsername = new TextBox();
        private TextBox txtMessage = new TextBox();

        private Button btnServer = new Button();
        private Button btnConnect = new Button();
        private Button btnSend = new Button();
        private Button btnDisconnect = new Button();

        private ListBox lstMessages = new ListBox();
        private ListBox lstClients = new ListBox();

        private Label lblStatus = new Label();

        public Form1()
        {
            InitializeComponent();

            Text = "YMH219 Chat Uygulaması";
            Size = new Size(850, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblPort = new Label()
            {
                Text = "Port:",
                Location = new Point(20, 20),
                Size = new Size(50, 25)
            };

            txtPort.Location = new Point(70, 20);
            txtPort.Size = new Size(70, 25);
            txtPort.Text = "5000";

            btnServer.Text = "Sunucuyu Başlat";
            btnServer.Location = new Point(155, 18);
            btnServer.Size = new Size(140, 30);
            btnServer.Click += BtnServer_Click;

            txtUsername.Location = new Point(320, 20);
            txtUsername.Size = new Size(120, 25);
            txtUsername.Text = "Kullanici";

            btnConnect.Text = "Bağlan";
            btnConnect.Location = new Point(455, 18);
            btnConnect.Size = new Size(90, 30);
            btnConnect.Click += BtnConnect_Click;

            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.Location = new Point(555, 18);
            btnDisconnect.Size = new Size(130, 30);
            btnDisconnect.Click += BtnDisconnect_Click;

            lblStatus.Text = "Durum: Bağlantı yok";
            lblStatus.Location = new Point(20, 65);
            lblStatus.Size = new Size(400, 25);

            lstMessages.Location = new Point(20, 100);
            lstMessages.Size = new Size(570, 350);

            Label lblClients = new Label()
            {
                Text = "Bağlı İstemciler",
                Location = new Point(610, 100),
                Size = new Size(180, 25),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            lstClients.Location = new Point(610, 130);
            lstClients.Size = new Size(200, 320);

            txtMessage.Location = new Point(20, 475);
            txtMessage.Size = new Size(450, 30);

            btnSend.Text = "Mesaj Gönder";
            btnSend.Location = new Point(485, 473);
            btnSend.Size = new Size(130, 35);
            btnSend.Click += async (s, e) => await SendMessageAsync();

            Controls.Add(lblPort);
            Controls.Add(txtPort);
            Controls.Add(btnServer);
            Controls.Add(txtUsername);
            Controls.Add(btnConnect);
            Controls.Add(btnDisconnect);
            Controls.Add(lblStatus);
            Controls.Add(lstMessages);
            Controls.Add(lblClients);
            Controls.Add(lstClients);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
        }

        private async void BtnServer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port) ||
                port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port numarası girin.");
                return;
            }

            try
            {
                server = new TcpListener(IPAddress.Any, port);
                server.Start();

                serverRunning = true;

                lblStatus.Text = "Durum: Sunucu çalışıyor";
                AddLog("Sunucu başlatıldı. Port: " + port);

                btnServer.Enabled = false;

                _ = AcceptClientsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucu başlatılamadı: " + ex.Message);
            }

            await Task.CompletedTask;
        }

        private async Task AcceptClientsAsync()
        {
            while (serverRunning)
            {
                try
                {
                    TcpClient newClient =
                        await server!.AcceptTcpClientAsync();

                    _ = HandleClientAsync(newClient);
                }
                catch (Exception ex)
                {
                    if (serverRunning)
                        AddLog("Sunucu hatası: " + ex.Message);

                    break;
                }
            }
        }

        private async Task HandleClientAsync(TcpClient newClient)
        {
            StreamReader clientReader =
                new StreamReader(newClient.GetStream());

            StreamWriter clientWriter =
                new StreamWriter(newClient.GetStream())
                {
                    AutoFlush = true
                };

            string? username = null;

            try
            {
                username = await clientReader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(username))
                    return;

                clients.TryAdd(newClient, clientWriter);

                AddClient(username);
                AddLog(username + " sunucuya bağlandı.");

                await BroadcastAsync(
                    username + " sohbete katıldı.");

                string? message;

                while ((message =
                    await clientReader.ReadLineAsync()) != null)
                {
                    if (client == null || !client.Connected)
                    {
                        AddLog(message);
                    }

                    await BroadcastAsync(message);
                }
            }
            catch (Exception ex)
            {
                AddLog("İstemci bağlantı hatası: " + ex.Message);
            }
            finally
            {
                if (username != null)
                {
                    clients.TryRemove(newClient, out _);
                    RemoveClient(username);

                    if (serverRunning)
                        await BroadcastAsync(
                            username + " bağlantıyı kesti.");

                    AddLog(username + " bağlantısı kapandı.");
                }

                newClient.Close();
            }
        }

        private Task BroadcastAsync(string message)
        {
            lock (writeLock)
            {
                foreach (var item in clients)
                {
                    try
                    {
                        item.Value.WriteLine(message);
                    }
                    catch
                    {
                        // Bağlantısı kapanan istemci atlanır.
                    }
                }
            }

            return Task.CompletedTask;
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            if (client != null && client.Connected)
            {
                MessageBox.Show("Zaten bir bağlantınız var.");
                return;
            }

            if (!int.TryParse(txtPort.Text, out int port) ||
                port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port girin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Kullanıcı adı girin.");
                return;
            }

            try
            {
                client = new TcpClient();

                await client.ConnectAsync("127.0.0.1", port);

                reader = new StreamReader(client.GetStream());

                writer = new StreamWriter(client.GetStream())
                {
                    AutoFlush = true
                };

                await writer.WriteLineAsync(txtUsername.Text.Trim());

                lblStatus.Text = "Durum: Sunucuya bağlandı";

                AddLog("Sunucuya bağlanıldı.");

                _ = ReceiveMessagesAsync();
            }
            catch (Exception ex)
            {
                client?.Close();
                client = null;

                MessageBox.Show(
                    "Bağlantı kurulamadı: " + ex.Message);
            }
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                string? message;

                while (reader != null &&
                    (message = await reader.ReadLineAsync()) != null)
                {
                    AddLog(message);
                }
            }
            catch (Exception ex)
            {
                AddLog("Mesaj alma hatası: " + ex.Message);
            }
            finally
            {
                if (client != null)
                {
                    client.Close();
                    client = null;
                    reader = null;
                    writer = null;

                    AddLog("Sunucu bağlantısı kapandı.");
                    UpdateStatus();
                }
            }
        }

        private async Task SendMessageAsync()
        {
            if (writer == null || client == null ||
                !client.Connected)
            {
                MessageBox.Show("Önce sunucuya bağlanın.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            try
            {
                string message =
                      txtUsername.Text + ": " + txtMessage.Text;


                await writer.WriteLineAsync(message);

                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + ex.Message);
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            client?.Close();
            client = null;
            reader = null;
            writer = null;

            UpdateStatus();
            AddLog("Bağlantı kesildi.");
        }

        private void AddLog(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => AddLog(message)));
                }
                catch { }

                return;
            }

            lstMessages.Items.Add(
                DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")
                + " | " + message);

            if (lstMessages.Items.Count > 0)
                lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }

        private void AddClient(string username)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => AddClient(username)));
                }
                catch { }

                return;
            }

            lstClients.Items.Add(username);
        }

        private void RemoveClient(string username)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => RemoveClient(username)));
                }
                catch { }

                return;
            }

            lstClients.Items.Remove(username);
        }

        private void UpdateStatus()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(UpdateStatus));
                }
                catch { }

                return;
            }

            lblStatus.Text = "Durum: Bağlantı yok";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            serverRunning = false;
            server?.Stop();
            client?.Close();

            foreach (var item in clients)
                item.Key.Close();

            base.OnFormClosing(e);
        }
    }
}


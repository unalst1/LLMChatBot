using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace LLMChatbot
{
    public partial class Form1 : Form
    {
        // API ayarları
        private string apiKey = "AIzaSyCsHhp_x2QBdwlAX_MgACxTINjB3NosFhA";
        private HttpClient httpClient;
        private List<ChatMessage> conversationHistory = new List<ChatMessage>();

        public Form1()
        {
            InitializeComponent();
            InitializeChatbot();
        }

        private void InitializeChatbot()
        {
            httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            // Model seçeneklerini doldur
            LoadModelOptions();

            // Başlangıç mesajı
            AddMessageToConversation("Sistem",
                "Merhaba! Google Gemini AI Chatbot'um. Size nasıl yardımcı olabilirim?",
                Color.Blue);
        }

        private void LoadModelOptions()
        {
            cmbModel.Items.Clear();
            cmbModel.Items.AddRange(new string[] {
                "gemini-1.5-flash-latest",
                "gemini-1.5-pro-latest",
                "gemini-1.0-pro-latest"
            });

            if (cmbModel.Items.Count > 0)
                cmbModel.SelectedIndex = 0;
        }

        // Enter tuşu ile mesaj gönderme
        private void txtUserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnSend.PerformClick();
            }
        }

        // Mesaj gönderme butonu
        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessage();
        }

        private async Task SendMessage()
        {
            string userMessage = txtUserInput.Text.Trim();

            if (string.IsNullOrEmpty(userMessage))
            {
                MessageBox.Show("Lütfen bir mesaj yazın.", "Uyarı");
                return;
            }

            // Kullanıcı mesajını ekrana ekle
            AddMessageToConversation("Sen", userMessage, Color.DarkGreen);
            txtUserInput.Clear();
            txtUserInput.Enabled = false;
            btnSend.Enabled = false;

            // Durumu güncelle
            UpdateStatus("Yanıt veriliyor...", Color.Orange);

            // API key'i al
            apiKey = txtApiKey.Text.Trim();

            try
            {
                string aiResponse;

                if (string.IsNullOrEmpty(apiKey))
                {
                    // DEMO MODU
                    aiResponse = GetDemoResponse(userMessage);
                    UpdateStatus("Demo Modu", Color.Blue);
                }
                else
                {
                    // GERÇEK GEMINI API
                    aiResponse = await CallGeminiAsync(userMessage);
                    UpdateStatus("Hazır", Color.Green);
                }

                AddMessageToConversation("AI", aiResponse, Color.DarkBlue);
            }
            catch (Exception ex)
            {
                UpdateStatus("Hata", Color.Red);
                AddMessageToConversation("Sistem", $"Hata: {ex.Message}", Color.Red);
            }
            finally
            {
                txtUserInput.Enabled = true;
                btnSend.Enabled = true;
                txtUserInput.Focus();
            }
        }

        // Demo yanıtları
        private string GetDemoResponse(string message)
        {
            message = message.ToLower();

            if (message.Contains("merhaba") || message.Contains("selam"))
                return "Merhaba! Demo modundayım. API key girerseniz gerçek Gemini AI ile konuşabilirsiniz.";
            else if (message.Contains("nasılsın"))
                return "Teşekkürler! Ben bir AI asistanıyım. API key: https://makersuite.google.com/app/apkey";
            else if (message.Contains("adın ne"))
                return "Ben Gemini AI Chatbot'um. C# ile geliştirildim.";
            else if (message.Contains("yardım"))
                return "API Key almak için: https://makersuite.google.com/app/apkey";
            else
                return "Mesajınızı aldım. Demo modundayım.\n\nGerçek AI için API Key girin:\n1. https://makersuite.google.com/app/apkey\n2. 'Create API Key'\n3. Anahtarı kopyala\n4. Yukarıdaki kutuya yapıştır";
        }

        // Gemini API çağrısı
        private async Task<string> CallGeminiAsync(string userMessage)
        {
            if (cmbModel.SelectedItem == null)
            {
                throw new Exception("Lütfen bir model seçin");
            }

            string modelName = cmbModel.SelectedItem.ToString();
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = userMessage }
                        }
                    }
                }
            };

            var jsonContent = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);

                    if (jsonResponse.candidates != null && jsonResponse.candidates.Count > 0)
                    {
                        if (jsonResponse.candidates[0].content != null &&
                            jsonResponse.candidates[0].content.parts != null &&
                            jsonResponse.candidates[0].content.parts.Count > 0)
                        {
                            return jsonResponse.candidates[0].content.parts[0].text.ToString();
                        }
                    }

                    return "Yanıt alındı ancak format beklenenden farklı.";
                }
                catch (Exception ex)
                {
                    throw new Exception($"Yanıt işlenemedi: {ex.Message}");
                }
            }
            else
            {
                throw new Exception($"API Hatası ({response.StatusCode}): {responseContent}");
            }
        }

        private void AddMessageToConversation(string sender, string message, Color color)
        {
            txtConversation.SelectionStart = txtConversation.TextLength;
            txtConversation.SelectionLength = 0;

            txtConversation.SelectionColor = color;
            txtConversation.AppendText($"{sender}: {message}\n\n");
            txtConversation.SelectionColor = txtConversation.ForeColor;

            txtConversation.ScrollToCaret();
        }

        private void UpdateStatus(string status, Color color)
        {
            lblStatus.Text = status;
            lblStatus.ForeColor = color;
        }

        // Konuşmayı temizle
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtConversation.Clear();
            conversationHistory.Clear();
            AddMessageToConversation("Sistem",
                "Konuşma temizlendi. Size nasıl yardımcı olabilirim?",
                Color.Blue);
        }

        // Model değiştiğinde
        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Boş bırakabilirsiniz veya log ekleyebilirsiniz
        }

        // API Key göster/gizle butonu - BU METOD EKSİKTİ!
        private void btnToggleKey_Click(object sender, EventArgs e)
        {
            if (txtApiKey.PasswordChar == '*')
            {
                txtApiKey.PasswordChar = '\0';
                btnToggleKey.Text = "🔒";
            }
            else
            {
                txtApiKey.PasswordChar = '*';
                btnToggleKey.Text = "👁️";
            }
        }
    }

    // Yardımcı sınıf
    public class ChatMessage
    {
        public string role { get; set; }
        public string content { get; set; }
    }
}
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using RMCFlowComercioLocal.Infrastructure;

namespace RMCFlowComercioLocal
{
    internal sealed class MainForm : Form
    {
        private readonly LocalDatabase _database;
        private readonly TextBox _legalName = new TextBox();
        private readonly TextBox _tradeName = new TextBox();
        private readonly TextBox _document = new TextBox();
        private readonly TextBox _companyPhone = new TextBox();
        private readonly TextBox _companyEmail = new TextBox();
        private readonly TextBox _companyAddress = new TextBox();
        private readonly TextBox _adminName = new TextBox();
        private readonly TextBox _adminEmail = new TextBox();
        private readonly TextBox _requestCode = new TextBox();
        private readonly TextBox _signedLicense = new TextBox();
        private readonly Label _logoStatus = new Label();
        private readonly Label _status = new Label();
        private string _logoBase64;
        private string _logoMime;

        public MainForm(LocalDatabase database)
        {
            _database = database;
            Text = "RMC Flow Comércio Local";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(940, 900);
            MinimumSize = new Size(760, 620);
            AutoScroll = true;
            BackColor = Color.FromArgb(7, 20, 44);
            ForeColor = Color.White;
            BuildInterface();
        }

        private void BuildInterface()
        {
            Controls.Add(new Label { Text = "RMC Flow Comércio Local", Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = Color.FromArgb(78, 224, 232), AutoSize = true, Location = new Point(34, 24) });
            Controls.Add(new Label { Text = "Ativação permanente — comércio e serviços", AutoSize = true, Location = new Point(37, 68), ForeColor = Color.FromArgb(201, 226, 244) });

            var company = new GroupBox { Text = "1. Dados da empresa", Location = new Point(34, 98), Size = new Size(820, 350), ForeColor = Color.White };
            var fields = new TableLayoutPanel { Location = new Point(12, 28), Size = new Size(790, 210), ColumnCount = 2, RowCount = 3 };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (var i = 0; i < 3; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
            AddField(fields, "Razão social *", _legalName, 0, 0);
            AddField(fields, "Nome fantasia *", _tradeName, 1, 0);
            AddField(fields, "CPF/CNPJ *", _document, 0, 1);
            AddField(fields, "Telefone / WhatsApp", _companyPhone, 1, 1);
            AddField(fields, "E-mail da empresa", _companyEmail, 0, 2);
            AddField(fields, "Endereço", _companyAddress, 1, 2);
            company.Controls.Add(fields);

            company.Controls.Add(new Label { Text = "Logo da empresa (opcional, PNG ou JPG até 2 MB)", AutoSize = true, Location = new Point(18, 252), ForeColor = Color.FromArgb(218, 236, 250) });
            _logoStatus.Text = "Nenhuma logo selecionada";
            _logoStatus.AutoSize = true;
            _logoStatus.Location = new Point(18, 282);
            _logoStatus.ForeColor = Color.FromArgb(201, 226, 244);
            company.Controls.Add(_logoStatus);
            var chooseLogo = Button("Selecionar logo...", 620, 270, 165);
            chooseLogo.Click += ChooseLogo;
            company.Controls.Add(chooseLogo);
            Controls.Add(company);

            var admin = new GroupBox { Text = "2. Administrador da conta de acesso", Location = new Point(34, 462), Size = new Size(820, 112), ForeColor = Color.White };
            var adminFields = new TableLayoutPanel { Location = new Point(12, 26), Size = new Size(790, 72), ColumnCount = 2, RowCount = 1 };
            adminFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            adminFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            adminFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            AddField(adminFields, "Nome do administrador *", _adminName, 0, 0);
            AddField(adminFields, "E-mail de acesso *", _adminEmail, 1, 0);
            admin.Controls.Add(adminFields);
            Controls.Add(admin);

            Controls.Add(new Label { Text = "3. Gere o código deste computador e informe-o no Painel de Licenças", AutoSize = true, Location = new Point(34, 590), ForeColor = Color.FromArgb(218, 236, 250) });
            _requestCode.Location = new Point(34, 618);
            _requestCode.Size = new Size(545, 30);
            _requestCode.ReadOnly = true;
            _requestCode.Font = new Font("Segoe UI", 10);
            Controls.Add(_requestCode);
            var generate = Button("Gerar código", 594, 612, 180);
            generate.Click += GenerateRequestCode;
            Controls.Add(generate);

            Controls.Add(new Label { Text = "4. Cole abaixo a licença assinada recebida da RMC Sites", AutoSize = true, Location = new Point(34, 666), ForeColor = Color.FromArgb(218, 236, 250) });
            _signedLicense.Location = new Point(34, 692);
            _signedLicense.Size = new Size(820, 112);
            _signedLicense.Multiline = true;
            _signedLicense.ScrollBars = ScrollBars.Vertical;
            _signedLicense.Font = new Font("Consolas", 9);
            Controls.Add(_signedLicense);
            var activate = Button("Validar e ativar licença", 34, 820, 225);
            activate.Click += Activate;
            Controls.Add(activate);
            _status.Location = new Point(34, 872);
            _status.Size = new Size(820, 64);
            _status.ForeColor = Color.FromArgb(201, 226, 244);
            _status.Text = "Os dados da empresa serão salvos nesta instalação e usados nos documentos do sistema. A licença pode ser validada offline.";
            Controls.Add(_status);
        }

        private static Button Button(string text, int x, int y, int width)
        {
            return new Button { Text = text, Location = new Point(x, y), Size = new Size(width, 38), BackColor = Color.FromArgb(24, 189, 200), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        }

        private static void AddField(TableLayoutPanel panel, string title, TextBox textBox, int column, int row)
        {
            var group = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            var label = new Label { Text = title, Dock = DockStyle.Top, Height = 22, ForeColor = Color.FromArgb(218, 236, 250) };
            textBox.Dock = DockStyle.Top;
            textBox.Height = 30;
            textBox.Font = new Font("Segoe UI", 10);
            group.Controls.Add(textBox);
            group.Controls.Add(label);
            panel.Controls.Add(group, column, row);
        }

        private void ChooseLogo(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "Imagens PNG e JPEG|*.png;*.jpg;*.jpeg", Title = "Selecionar logo da empresa" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var info = new FileInfo(dialog.FileName);
                if (info.Length > 2 * 1024 * 1024) { MessageBox.Show("A logo deve ter no máximo 2 MB."); return; }
                var extension = Path.GetExtension(dialog.FileName).ToLowerInvariant();
                if (extension != ".png" && extension != ".jpg" && extension != ".jpeg") { MessageBox.Show("Selecione uma imagem PNG ou JPG."); return; }
                try
                {
                    using (var image = Image.FromFile(dialog.FileName))
                    {
                        _logoBase64 = Convert.ToBase64String(File.ReadAllBytes(dialog.FileName));
                        _logoMime = extension == ".png" ? "image/png" : "image/jpeg";
                        _logoStatus.Text = "Logo selecionada: " + Path.GetFileName(dialog.FileName);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Não foi possível abrir a imagem selecionada.\n" + ex.Message, "Logo da empresa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        private void GenerateRequestCode(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_document.Text)) { _status.Text = "Informe o CPF/CNPJ da empresa para gerar a solicitação."; return; }
            try
            {
                _requestCode.Text = LicenseService.CreateRequestCode(_document.Text);
                _requestCode.Focus();
                _requestCode.SelectAll();
                try { Clipboard.SetText(_requestCode.Text); } catch { }
                _status.ForeColor = Color.FromArgb(201, 226, 244);
                _status.Text = "Código gerado e copiado. Cole-o no Painel de Licenças da RMC Sites.";
            }
            catch (Exception ex) { _status.Text = ex.Message; }
        }

        private void Activate(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_legalName.Text) || string.IsNullOrWhiteSpace(_tradeName.Text) || string.IsNullOrWhiteSpace(_document.Text) || string.IsNullOrWhiteSpace(_adminName.Text) || string.IsNullOrWhiteSpace(_adminEmail.Text))
            {
                _status.Text = "Preencha razão social, nome fantasia, CPF/CNPJ e os dados do administrador.";
                return;
            }
            if (string.IsNullOrWhiteSpace(_requestCode.Text)) { _status.Text = "Primeiro gere o código de solicitação deste computador."; return; }
            var publicKey = Path.Combine(Application.StartupPath, "keys", "license-public.pem");
            string result;
            if (!LicenseService.TryValidateSignedLicense(_signedLicense.Text, _requestCode.Text, publicKey, out result)) { _status.Text = result; return; }

            // A ficha da empresa é gravada na mesma chave de configuração lida por
            // Configurações e pelos cabeçalhos de PDV, OS, orçamento e garantia.
            _database.Set("company_legal_name", _legalName.Text.Trim());
            _database.Set("company_trade_name", _tradeName.Text.Trim());
            _database.Set("company_document", _document.Text.Trim());
            _database.Set("company_phone", _companyPhone.Text.Trim());
            _database.Set("company_email", _companyEmail.Text.Trim());
            _database.Set("company_address", _companyAddress.Text.Trim());
            _database.Set("company_logo_base64", _logoBase64 ?? "");
            _database.Set("company_logo_mime", _logoMime ?? "");
            _database.Set("license_admin_name", _adminName.Text.Trim());
            _database.Set("license_admin_email", _adminEmail.Text.Trim());
            _database.Set("license_request_code", _requestCode.Text);
            _database.Set("license_code", result);
            _database.Set("license_status", "activated");

            _status.ForeColor = Color.FromArgb(102, 241, 177);
            _status.Text = "Licença " + result + " validada. Os dados da empresa foram salvos.";
            Hide();
            using (var setup = new FirstUserForm(_database))
            {
                if (setup.ShowDialog() != DialogResult.OK) { Close(); return; }
            }
            using (var login = new LoginForm(_database))
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    _database.BeginSession(login.User);
                    using (var app = new AppForm(_database, login.User)) app.ShowDialog();
                }
            }
            Close();
        }
    }
}

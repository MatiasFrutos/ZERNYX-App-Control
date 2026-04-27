/*
  ============================================================
  ZERNYX APP CONTROL
  Archivo: MainForm.cs

  Desarrollo realizado por Matías Isaac Frutos Gonzales
  a través de ZERNYX.

  Ajuste visual:
  - Estética blanco y negro profesional
  - Header corregido sin superposición
  - Sidebar más ancha y cómoda
  - Panel MODO SOPORTE corregido con RichTextBox visible
  - Cards blancas con borde fino
  - Tabla clara, limpia y compacta
  - Acciones laterales prolijas
  ============================================================
*/

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZERNYX_App_Control
{
    public class MainForm : Form
    {
        private readonly List<AppInfo> _apps = new List<AppInfo>();
        private readonly BindingSource _binding = new BindingSource();

        private Panel rootPanel;
        private Panel headerPanel;
        private Panel headerLeftPanel;
        private Panel headerRightPanel;
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel searchPanel;
        private Panel cardsPanel;
        private Panel tablePanel;
        private Panel statusPanel;

        private Label lblLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblStatus;
        private Label lblTotalApps;
        private Label lblRunningApps;
        private Label lblStoppedApps;
        private Label lblExecutableApps;

        private TextBox txtSearch;
        private CheckBox chkOnlyExecutable;

        private Button btnRefresh;
        private Button btnStart;
        private Button btnClose;
        private Button btnRestart;
        private Button btnOpenLocation;

        private DataGridView gridApps;

        private readonly Color BgApp = Color.FromArgb(242, 243, 245);
        private readonly Color BgHeader = Color.FromArgb(10, 10, 10);
        private readonly Color BgSidebar = Color.FromArgb(15, 15, 15);
        private readonly Color Border = Color.FromArgb(214, 214, 214);
        private readonly Color BorderDark = Color.FromArgb(44, 44, 44);
        private readonly Color TextDark = Color.FromArgb(20, 20, 20);
        private readonly Color TextMuted = Color.FromArgb(110, 110, 110);
        private readonly Color TextWhite = Color.White;
        private readonly Color AccentGreen = Color.FromArgb(16, 163, 74);
        private readonly Color AccentGray = Color.FromArgb(108, 117, 125);

        public MainForm()
        {
            BuildUi();
            Load += MainForm_Load;
            Resize += MainForm_Resize;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadApplicationsAsync();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            AdjustResponsiveLayout();
        }

        private void BuildUi()
        {
            Text = "ZERNYX App Control";
            Width = 1320;
            Height = 780;
            MinimumSize = new Size(1120, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgApp;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            rootPanel = new Panel();
            rootPanel.Dock = DockStyle.Fill;
            rootPanel.BackColor = BgApp;
            rootPanel.Padding = new Padding(14);

            BuildHeader();
            BuildSidebar();
            BuildMainPanel();
            BuildStatusBar();

            Controls.Add(rootPanel);

            rootPanel.Controls.Add(mainPanel);
            rootPanel.Controls.Add(sidebarPanel);
            rootPanel.Controls.Add(statusPanel);
            rootPanel.Controls.Add(headerPanel);
        }

        private void BuildHeader()
        {
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 118;
            headerPanel.BackColor = BgHeader;
            headerPanel.Padding = new Padding(0);
            headerPanel.Paint += PaintDarkBorder;

            headerLeftPanel = new Panel();
            headerLeftPanel.Dock = DockStyle.Fill;
            headerLeftPanel.BackColor = BgHeader;

            headerRightPanel = new Panel();
            headerRightPanel.Dock = DockStyle.Right;
            headerRightPanel.Width = 190;
            headerRightPanel.BackColor = BgHeader;

            lblLogo = new Label();
            lblLogo.Text = "Z";
            lblLogo.Size = new Size(52, 52);
            lblLogo.Location = new Point(20, 32);
            lblLogo.BackColor = Color.White;
            lblLogo.ForeColor = Color.Black;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Font = new Font("Segoe UI Black", 23F, FontStyle.Bold);

            lblTitle = new Label();
            lblTitle.Text = "ZERNYX App Control";
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(780, 42);
            lblTitle.Location = new Point(92, 24);
            lblTitle.ForeColor = TextWhite;
            lblTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblSubtitle = new Label();
            lblSubtitle.Text = "Administrador técnico de aplicaciones instaladas, procesos activos y acciones rápidas.";
            lblSubtitle.AutoSize = false;
            lblSubtitle.Size = new Size(900, 26);
            lblSubtitle.Location = new Point(95, 70);
            lblSubtitle.ForeColor = Color.FromArgb(205, 205, 205);
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;

            Label lblBadge = new Label();
            lblBadge.Text = "LOCAL TOOL";
            lblBadge.Size = new Size(118, 30);
            lblBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblBadge.BackColor = Color.White;
            lblBadge.ForeColor = Color.Black;
            lblBadge.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblBadge.Location = new Point(headerRightPanel.Width - lblBadge.Width - 26, 44);

            headerRightPanel.Resize += delegate
            {
                lblBadge.Location = new Point(
                    headerRightPanel.Width - lblBadge.Width - 26,
                    44
                );
            };

            headerRightPanel.Controls.Add(lblBadge);

            headerLeftPanel.Controls.Add(lblLogo);
            headerLeftPanel.Controls.Add(lblTitle);
            headerLeftPanel.Controls.Add(lblSubtitle);

            headerPanel.Controls.Add(headerLeftPanel);
            headerPanel.Controls.Add(headerRightPanel);
        }

        private void BuildSidebar()
        {
            sidebarPanel = new Panel();
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Width = 290;
            sidebarPanel.BackColor = BgSidebar;
            sidebarPanel.Padding = new Padding(14);
            sidebarPanel.Paint += PaintDarkBorder;

            Label lblActions = new Label();
            lblActions.Text = "ACCIONES";
            lblActions.AutoSize = true;
            lblActions.Location = new Point(18, 18);
            lblActions.ForeColor = Color.FromArgb(185, 185, 185);
            lblActions.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);

            btnRefresh = CreateSideButton("Actualizar listado", 18, 48);
            btnStart = CreateSideButton("Iniciar aplicación", 18, 94);
            btnClose = CreateSideButton("Cerrar aplicación", 18, 140);
            btnRestart = CreateSideButton("Reiniciar aplicación", 18, 186);
            btnOpenLocation = CreateSideButton("Abrir ubicación", 18, 232);

            btnRefresh.Click += async delegate { await LoadApplicationsAsync(); };
            btnStart.Click += delegate { StartSelectedApp(); };
            btnClose.Click += async delegate { await CloseSelectedAppAsync(true); };
            btnRestart.Click += async delegate { await RestartSelectedAppAsync(); };
            btnOpenLocation.Click += delegate { OpenSelectedLocation(); };

            Panel infoPanel = new Panel();
            infoPanel.Location = new Point(18, 310);
            infoPanel.Size = new Size(240, 230);
            infoPanel.BackColor = Color.FromArgb(20, 20, 20);
            infoPanel.Paint += PaintSideInnerBorder;

            Label lblSupportTitle = new Label();
            lblSupportTitle.Text = "MODO SOPORTE";
            lblSupportTitle.AutoSize = false;
            lblSupportTitle.Size = new Size(210, 24);
            lblSupportTitle.Location = new Point(14, 14);
            lblSupportTitle.ForeColor = Color.White;
            lblSupportTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblSupportTitle.TextAlign = ContentAlignment.MiddleLeft;

            RichTextBox txtSupportInfo = new RichTextBox();
            txtSupportInfo.Location = new Point(14, 46);
            txtSupportInfo.Size = new Size(210, 165);
            txtSupportInfo.BorderStyle = BorderStyle.None;
            txtSupportInfo.ReadOnly = true;
            txtSupportInfo.TabStop = false;
            txtSupportInfo.ScrollBars = RichTextBoxScrollBars.None;
            txtSupportInfo.BackColor = Color.FromArgb(20, 20, 20);
            txtSupportInfo.ForeColor = Color.FromArgb(205, 205, 205);
            txtSupportInfo.Font = new Font("Segoe UI", 8.7F, FontStyle.Regular);
            txtSupportInfo.Text =
                "Para cerrar algunas apps protegidas, ejecutá esta herramienta como administrador.\n\n" +
                "Las apps Store pueden no mostrar una ruta .exe directa.\n\n" ;

            infoPanel.Controls.Add(lblSupportTitle);
            infoPanel.Controls.Add(txtSupportInfo);

            sidebarPanel.Controls.Add(lblActions);
            sidebarPanel.Controls.Add(btnRefresh);
            sidebarPanel.Controls.Add(btnStart);
            sidebarPanel.Controls.Add(btnClose);
            sidebarPanel.Controls.Add(btnRestart);
            sidebarPanel.Controls.Add(btnOpenLocation);
            sidebarPanel.Controls.Add(infoPanel);
        }

        private void BuildMainPanel()
        {
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = BgApp;
            mainPanel.Padding = new Padding(14, 0, 0, 0);

            BuildSearchPanel();
            BuildCardsPanel();
            BuildTablePanel();

            mainPanel.Controls.Add(tablePanel);
            mainPanel.Controls.Add(cardsPanel);
            mainPanel.Controls.Add(searchPanel);
        }

        private void BuildSearchPanel()
        {
            searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 78;
            searchPanel.BackColor = Color.White;
            searchPanel.Padding = new Padding(16);
            searchPanel.Paint += PaintLightBorder;

            Label lblSearch = new Label();
            lblSearch.Text = "Buscar";
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(18, 11);
            lblSearch.ForeColor = TextDark;
            lblSearch.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            txtSearch = new TextBox();
            txtSearch.Width = 360;
            txtSearch.Height = 34;
            txtSearch.Location = new Point(18, 31);
            txtSearch.PlaceholderText = "Filtrar por nombre, editor, versión o ejecutable...";
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = TextDark;
            txtSearch.TextChanged += delegate { ApplyFilters(); };

            chkOnlyExecutable = new CheckBox();
            chkOnlyExecutable.Text = "Solo con ejecutable detectado";
            chkOnlyExecutable.AutoSize = true;
            chkOnlyExecutable.Location = new Point(396, 35);
            chkOnlyExecutable.ForeColor = TextDark;
            chkOnlyExecutable.CheckedChanged += delegate { ApplyFilters(); };

            Label lblHint = new Label();
            lblHint.Text = "Tip: seleccioná una fila y usá una acción desde el panel izquierdo.";
            lblHint.AutoSize = true;
            lblHint.ForeColor = TextMuted;
            lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(chkOnlyExecutable);
            searchPanel.Controls.Add(lblHint);

            searchPanel.Resize += delegate
            {
                lblHint.Location = new Point(searchPanel.Width - lblHint.Width - 18, 37);
                lblHint.Visible = searchPanel.Width > 920;
            };
        }

        private void BuildCardsPanel()
        {
            cardsPanel = new Panel();
            cardsPanel.Dock = DockStyle.Top;
            cardsPanel.Height = 100;
            cardsPanel.BackColor = BgApp;
            cardsPanel.Padding = new Padding(0, 12, 0, 12);

            Panel cardTotal = CreateMetricCard("TOTAL APPS", "0", "Aplicaciones detectadas", 0);
            Panel cardRunning = CreateMetricCard("ACTIVAS", "0", "Procesos ejecutándose", 1);
            Panel cardStopped = CreateMetricCard("DETENIDAS", "0", "Sin proceso activo", 2);
            Panel cardExecutable = CreateMetricCard("EJECUTABLES", "0", "Con ruta válida", 3);

            lblTotalApps = GetMetricValueLabel(cardTotal);
            lblRunningApps = GetMetricValueLabel(cardRunning);
            lblStoppedApps = GetMetricValueLabel(cardStopped);
            lblExecutableApps = GetMetricValueLabel(cardExecutable);

            cardsPanel.Controls.Add(cardTotal);
            cardsPanel.Controls.Add(cardRunning);
            cardsPanel.Controls.Add(cardStopped);
            cardsPanel.Controls.Add(cardExecutable);

            cardsPanel.Resize += delegate
            {
                LayoutMetricCards();
            };
        }

        private Panel CreateMetricCard(string title, string value, string description, int index)
        {
            Panel card = new Panel();
            card.Height = 76;
            card.BackColor = Color.White;
            card.Tag = index;
            card.Paint += PaintLightBorder;

            Label lblCardTitle = new Label();
            lblCardTitle.Text = title;
            lblCardTitle.AutoSize = true;
            lblCardTitle.Location = new Point(16, 11);
            lblCardTitle.ForeColor = TextMuted;
            lblCardTitle.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);

            Label lblCardValue = new Label();
            lblCardValue.Name = "metricValue";
            lblCardValue.Text = value;
            lblCardValue.AutoSize = true;
            lblCardValue.Location = new Point(16, 30);
            lblCardValue.ForeColor = Color.Black;
            lblCardValue.Font = new Font("Segoe UI Semibold", 19F, FontStyle.Bold);

            Label lblCardDesc = new Label();
            lblCardDesc.Text = description;
            lblCardDesc.AutoSize = true;
            lblCardDesc.Location = new Point(88, 42);
            lblCardDesc.ForeColor = TextMuted;
            lblCardDesc.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            card.Controls.Add(lblCardTitle);
            card.Controls.Add(lblCardValue);
            card.Controls.Add(lblCardDesc);

            return card;
        }

        private Label GetMetricValueLabel(Panel card)
        {
            foreach (Control control in card.Controls)
            {
                if (control is Label && control.Name == "metricValue")
                {
                    return (Label)control;
                }
            }

            return new Label();
        }

        private void LayoutMetricCards()
        {
            if (cardsPanel == null)
            {
                return;
            }

            int gap = 12;
            int count = 4;
            int availableWidth = cardsPanel.ClientSize.Width;
            int cardWidth = Math.Max(165, (availableWidth - (gap * (count - 1))) / count);

            foreach (Control control in cardsPanel.Controls)
            {
                if (control is Panel panel && panel.Tag != null)
                {
                    int index = Convert.ToInt32(panel.Tag);
                    panel.Width = cardWidth;
                    panel.Height = 76;
                    panel.Location = new Point(index * (cardWidth + gap), 12);
                }
            }
        }

        private void BuildTablePanel()
        {
            tablePanel = new Panel();
            tablePanel.Dock = DockStyle.Fill;
            tablePanel.BackColor = Color.White;
            tablePanel.Padding = new Padding(1);
            tablePanel.Paint += PaintLightBorder;

            gridApps = new DataGridView();
            gridApps.Dock = DockStyle.Fill;
            gridApps.BackgroundColor = Color.White;
            gridApps.BorderStyle = BorderStyle.None;
            gridApps.ReadOnly = true;
            gridApps.AllowUserToAddRows = false;
            gridApps.AllowUserToDeleteRows = false;
            gridApps.AllowUserToResizeRows = false;
            gridApps.MultiSelect = false;
            gridApps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridApps.AutoGenerateColumns = false;
            gridApps.RowHeadersVisible = false;
            gridApps.EnableHeadersVisualStyles = false;
            gridApps.GridColor = Color.FromArgb(234, 234, 234);
            gridApps.ColumnHeadersHeight = 40;
            gridApps.RowTemplate.Height = 34;
            gridApps.DataSource = _binding;
            gridApps.CellFormatting += GridApps_CellFormatting;

            gridApps.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            gridApps.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridApps.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold);
            gridApps.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 18, 18);
            gridApps.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            gridApps.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            gridApps.DefaultCellStyle.BackColor = Color.White;
            gridApps.DefaultCellStyle.ForeColor = TextDark;
            gridApps.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 235, 235);
            gridApps.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridApps.DefaultCellStyle.Font = new Font("Segoe UI", 8.9F, FontStyle.Regular);
            gridApps.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            gridApps.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 249, 249);
            gridApps.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;

            gridApps.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusText",
                HeaderText = "Estado",
                Width = 110
            });

            gridApps.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DisplayName",
                HeaderText = "Aplicación",
                Width = 280
            });

            gridApps.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DisplayVersion",
                HeaderText = "Versión",
                Width = 120
            });

            gridApps.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Publisher",
                HeaderText = "Editor",
                Width = 200
            });

            gridApps.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ExePath",
                HeaderText = "Ejecutable detectado",
                Width = 360
            });

            gridApps.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "InstallLocation",
                HeaderText = "Ubicación",
                Width = 320
            });

            tablePanel.Controls.Add(gridApps);
        }

        private void BuildStatusBar()
        {
            statusPanel = new Panel();
            statusPanel.Dock = DockStyle.Bottom;
            statusPanel.Height = 40;
            statusPanel.BackColor = Color.White;
            statusPanel.Padding = new Padding(16, 9, 16, 8);
            statusPanel.Paint += PaintLightBorder;

            lblStatus = new Label();
            lblStatus.Text = "Listo.";
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(16, 11);
            lblStatus.ForeColor = TextMuted;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            statusPanel.Controls.Add(lblStatus);
        }

        private Button CreateSideButton(string text, int x, int y)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = 240;
            button.Height = 38;
            button.Location = new Point(x, y);
            button.BackColor = Color.FromArgb(24, 24, 24);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(52, 52, 52);

            button.MouseEnter += delegate
            {
                button.BackColor = Color.White;
                button.ForeColor = Color.Black;
                button.FlatAppearance.BorderColor = Color.White;
            };

            button.MouseLeave += delegate
            {
                button.BackColor = Color.FromArgb(24, 24, 24);
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderColor = Color.FromArgb(52, 52, 52);
            };

            return button;
        }

        private async Task LoadApplicationsAsync()
        {
            SetBusy(true, "Cargando aplicaciones instaladas...");

            try
            {
                List<AppInfo> detected = await Task.Run(delegate
                {
                    List<AppInfo> apps = InstalledAppsProvider.GetInstalledApps();

                    foreach (AppInfo app in apps)
                    {
                        app.IsRunning = ProcessHelper.IsAppRunning(app);
                    }

                    return apps;
                });

                _apps.Clear();
                _apps.AddRange(detected.OrderBy(a => a.DisplayName));

                ApplyFilters();
                UpdateMetrics();

                lblStatus.Text = "Aplicaciones detectadas: " + _apps.Count + " · Última actualización: " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las aplicaciones.\n\nDetalle técnico:\n" + ex.Message,
                    "ZERNYX App Control",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ApplyFilters()
        {
            string q = "";

            if (txtSearch != null)
            {
                q = txtSearch.Text.Trim().ToLowerInvariant();
            }

            IEnumerable<AppInfo> result = _apps;

            if (!string.IsNullOrWhiteSpace(q))
            {
                result = result.Where(app =>
                    app.DisplayName.ToLowerInvariant().Contains(q) ||
                    app.Publisher.ToLowerInvariant().Contains(q) ||
                    app.DisplayVersion.ToLowerInvariant().Contains(q) ||
                    app.ExePath.ToLowerInvariant().Contains(q) ||
                    app.InstallLocation.ToLowerInvariant().Contains(q)
                );
            }

            if (chkOnlyExecutable != null && chkOnlyExecutable.Checked)
            {
                result = result.Where(app =>
                    !string.IsNullOrWhiteSpace(app.ExePath) &&
                    File.Exists(app.ExePath)
                );
            }

            List<AppInfo> list = result.ToList();

            _binding.DataSource = list;

            if (lblStatus != null)
            {
                lblStatus.Text = "Mostrando " + list.Count + " de " + _apps.Count + " aplicaciones.";
            }
        }

        private void UpdateMetrics()
        {
            int total = _apps.Count;
            int running = _apps.Count(a => a.IsRunning);
            int stopped = total - running;
            int executables = _apps.Count(a => !string.IsNullOrWhiteSpace(a.ExePath) && File.Exists(a.ExePath));

            if (lblTotalApps != null) lblTotalApps.Text = total.ToString();
            if (lblRunningApps != null) lblRunningApps.Text = running.ToString();
            if (lblStoppedApps != null) lblStoppedApps.Text = stopped.ToString();
            if (lblExecutableApps != null) lblExecutableApps.Text = executables.ToString();
        }

        private AppInfo GetSelectedApp()
        {
            if (gridApps != null &&
                gridApps.CurrentRow != null &&
                gridApps.CurrentRow.DataBoundItem is AppInfo)
            {
                return (AppInfo)gridApps.CurrentRow.DataBoundItem;
            }

            MessageBox.Show(
                "Seleccioná una aplicación de la lista.",
                "ZERNYX App Control",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            return null;
        }

        private void StartSelectedApp()
        {
            AppInfo app = GetSelectedApp();
            if (app == null) return;

            if (string.IsNullOrWhiteSpace(app.ExePath) || !File.Exists(app.ExePath))
            {
                MessageBox.Show(
                    "No se detectó un ejecutable válido para esta aplicación.\n\n" +
                    "Algunas apps no publican el .exe en el Registro de Windows.",
                    "No se puede iniciar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = app.ExePath;
                psi.UseShellExecute = true;
                psi.WorkingDirectory = Path.GetDirectoryName(app.ExePath) ?? "";

                Process.Start(psi);

                lblStatus.Text = "Aplicación iniciada: " + app.DisplayName;
                RefreshRunningState();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo iniciar la aplicación.\n\nDetalle técnico:\n" + ex.Message,
                    "Error al iniciar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async Task CloseSelectedAppAsync(bool showMessage)
        {
            AppInfo app = GetSelectedApp();
            if (app == null) return;

            if (string.IsNullOrWhiteSpace(app.ExePath))
            {
                MessageBox.Show(
                    "No se detectó un ejecutable asociado a esta aplicación.",
                    "No se puede cerrar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            SetBusy(true, "Cerrando " + app.DisplayName + "...");

            try
            {
                int closed = await Task.Run(delegate
                {
                    return ProcessHelper.CloseApp(app);
                });

                RefreshRunningState();

                if (showMessage)
                {
                    if (closed > 0)
                    {
                        MessageBox.Show(
                            "Se cerraron " + closed + " proceso(s) relacionado(s) con:\n\n" + app.DisplayName,
                            "Aplicación cerrada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    else
                    {
                        MessageBox.Show(
                            "No se encontraron procesos activos para cerrar.",
                            "Sin procesos activos",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }

                lblStatus.Text = "Cierre ejecutado para: " + app.DisplayName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cerrar la aplicación.\n\n" +
                    "Probablemente requiere permisos de administrador o el proceso está protegido.\n\n" +
                    "Detalle técnico:\n" + ex.Message,
                    "Error al cerrar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task RestartSelectedAppAsync()
        {
            AppInfo app = GetSelectedApp();
            if (app == null) return;

            if (string.IsNullOrWhiteSpace(app.ExePath) || !File.Exists(app.ExePath))
            {
                MessageBox.Show(
                    "No se detectó un ejecutable válido para reiniciar esta aplicación.",
                    "No se puede reiniciar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            SetBusy(true, "Reiniciando " + app.DisplayName + "...");

            try
            {
                await Task.Run(delegate
                {
                    ProcessHelper.CloseApp(app);
                });

                await Task.Delay(800);

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = app.ExePath;
                psi.UseShellExecute = true;
                psi.WorkingDirectory = Path.GetDirectoryName(app.ExePath) ?? "";

                Process.Start(psi);

                RefreshRunningState();

                lblStatus.Text = "Aplicación reiniciada: " + app.DisplayName;

                MessageBox.Show(
                    "Aplicación reiniciada:\n\n" + app.DisplayName,
                    "Reinicio completado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo reiniciar la aplicación.\n\nDetalle técnico:\n" + ex.Message,
                    "Error al reiniciar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void OpenSelectedLocation()
        {
            AppInfo app = GetSelectedApp();
            if (app == null) return;

            string path = "";

            if (!string.IsNullOrWhiteSpace(app.ExePath) && File.Exists(app.ExePath))
            {
                path = Path.GetDirectoryName(app.ExePath) ?? "";
            }
            else if (!string.IsNullOrWhiteSpace(app.InstallLocation) && Directory.Exists(app.InstallLocation))
            {
                path = app.InstallLocation;
            }

            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                MessageBox.Show(
                    "No se encontró una ubicación válida para abrir.",
                    "Ubicación no disponible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = path;
            psi.UseShellExecute = true;

            Process.Start(psi);
        }

        private void RefreshRunningState()
        {
            foreach (AppInfo app in _apps)
            {
                app.IsRunning = ProcessHelper.IsAppRunning(app);
            }

            ApplyFilters();
            UpdateMetrics();

            if (gridApps != null)
            {
                gridApps.Refresh();
            }
        }

        private void SetBusy(bool busy, string message = null)
        {
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            if (btnRefresh != null) btnRefresh.Enabled = !busy;
            if (btnStart != null) btnStart.Enabled = !busy;
            if (btnClose != null) btnClose.Enabled = !busy;
            if (btnRestart != null) btnRestart.Enabled = !busy;
            if (btnOpenLocation != null) btnOpenLocation.Enabled = !busy;
            if (txtSearch != null) txtSearch.Enabled = !busy;
            if (chkOnlyExecutable != null) chkOnlyExecutable.Enabled = !busy;

            if (!string.IsNullOrWhiteSpace(message) && lblStatus != null)
            {
                lblStatus.Text = message;
            }
        }

        private void GridApps_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridApps.Columns[e.ColumnIndex].DataPropertyName != "StatusText")
            {
                return;
            }

            if (!(gridApps.Rows[e.RowIndex].DataBoundItem is AppInfo app))
            {
                return;
            }

            e.CellStyle.Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold);

            if (app.IsRunning)
            {
                e.CellStyle.ForeColor = AccentGreen;
                e.Value = "● Activa";
            }
            else
            {
                e.CellStyle.ForeColor = AccentGray;
                e.Value = "○ Detenida";
            }
        }

        private void AdjustResponsiveLayout()
        {
            if (sidebarPanel != null)
            {
                if (Width < 1180)
                {
                    sidebarPanel.Width = 270;
                }
                else
                {
                    sidebarPanel.Width = 290;
                }
            }

            LayoutMetricCards();
        }

        private void PaintLightBorder(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;

            using (Pen pen = new Pen(Border, 1))
            {
                Rectangle rect = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void PaintDarkBorder(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;

            using (Pen pen = new Pen(BorderDark, 1))
            {
                Rectangle rect = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void PaintSideInnerBorder(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;

            using (Pen pen = new Pen(Color.FromArgb(48, 48, 48), 1))
            {
                Rectangle rect = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }
    }

    public class AppInfo
    {
        public string DisplayName { get; set; } = "";
        public string DisplayVersion { get; set; } = "";
        public string Publisher { get; set; } = "";
        public string InstallLocation { get; set; } = "";
        public string DisplayIcon { get; set; } = "";
        public string ExePath { get; set; } = "";
        public bool IsRunning { get; set; }

        public string StatusText
        {
            get
            {
                return IsRunning ? "Activa" : "Detenida";
            }
        }
    }

    public static class InstalledAppsProvider
    {
        private static readonly string[] RegistryPaths =
        {
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
        };

        public static List<AppInfo> GetInstalledApps()
        {
            Dictionary<string, AppInfo> result = new Dictionary<string, AppInfo>(StringComparer.OrdinalIgnoreCase);

            ReadHive(Registry.LocalMachine, result);
            ReadHive(Registry.CurrentUser, result);

            return result.Values
                .Where(app => !string.IsNullOrWhiteSpace(app.DisplayName))
                .Where(app => !IsSystemNoise(app.DisplayName))
                .OrderBy(app => app.DisplayName)
                .ToList();
        }

        private static void ReadHive(RegistryKey hive, Dictionary<string, AppInfo> result)
        {
            foreach (string path in RegistryPaths)
            {
                using (RegistryKey uninstallKey = hive.OpenSubKey(path))
                {
                    if (uninstallKey == null) continue;

                    foreach (string subKeyName in uninstallKey.GetSubKeyNames())
                    {
                        using (RegistryKey appKey = uninstallKey.OpenSubKey(subKeyName))
                        {
                            if (appKey == null) continue;

                            string name = ReadString(appKey, "DisplayName");
                            if (string.IsNullOrWhiteSpace(name)) continue;

                            string version = ReadString(appKey, "DisplayVersion");
                            string publisher = ReadString(appKey, "Publisher");
                            string installLocation = CleanPath(ReadString(appKey, "InstallLocation"));
                            string displayIcon = ReadString(appKey, "DisplayIcon");

                            string exePath = ResolveExecutable(displayIcon, installLocation);

                            string key = name + "|" + publisher + "|" + version;

                            if (!result.ContainsKey(key))
                            {
                                AppInfo app = new AppInfo();
                                app.DisplayName = name.Trim();
                                app.DisplayVersion = version.Trim();
                                app.Publisher = publisher.Trim();
                                app.InstallLocation = installLocation.Trim();
                                app.DisplayIcon = displayIcon.Trim();
                                app.ExePath = exePath.Trim();

                                result.Add(key, app);
                            }
                        }
                    }
                }
            }
        }

        private static string ReadString(RegistryKey key, string valueName)
        {
            object value = key.GetValue(valueName);
            return value == null ? "" : value.ToString();
        }

        private static bool IsSystemNoise(string name)
        {
            string n = name.ToLowerInvariant();

            string[] noise =
            {
                "security update",
                "update for",
                "hotfix",
                "servicing stack",
                "language pack",
                "redistributable",
                "runtime",
                "sdk",
                "driver package"
            };

            return noise.Any(word => n.Contains(word));
        }

        private static string ResolveExecutable(string displayIcon, string installLocation)
        {
            string iconPath = ExtractPathFromDisplayIcon(displayIcon);

            if (!string.IsNullOrWhiteSpace(iconPath) &&
                File.Exists(iconPath) &&
                iconPath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                return iconPath;
            }

            if (!string.IsNullOrWhiteSpace(installLocation) &&
                Directory.Exists(installLocation))
            {
                string exe = FindBestExecutable(installLocation);

                if (!string.IsNullOrWhiteSpace(exe))
                {
                    return exe;
                }
            }

            return "";
        }

        private static string ExtractPathFromDisplayIcon(string displayIcon)
        {
            if (string.IsNullOrWhiteSpace(displayIcon))
            {
                return "";
            }

            string value = displayIcon.Trim();

            if (value.StartsWith("\""))
            {
                int secondQuote = value.IndexOf('"', 1);

                if (secondQuote > 1)
                {
                    value = value.Substring(1, secondQuote - 1);
                }
            }
            else
            {
                int commaIndex = value.IndexOf(',');

                if (commaIndex > 0)
                {
                    value = value.Substring(0, commaIndex);
                }
            }

            value = value.Replace("\"", "").Trim();

            return CleanPath(value);
        }

        private static string CleanPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return "";
            }

            string cleaned = path.Trim().Trim('"');

            try
            {
                cleaned = Environment.ExpandEnvironmentVariables(cleaned);
            }
            catch
            {
                // Se conserva el valor original.
            }

            return cleaned;
        }

        private static string FindBestExecutable(string installLocation)
        {
            try
            {
                string[] exeFiles = Directory.GetFiles(installLocation, "*.exe", SearchOption.TopDirectoryOnly);

                if (exeFiles.Length == 0)
                {
                    return "";
                }

                string[] badWords =
                {
                    "unins",
                    "uninstall",
                    "setup",
                    "install",
                    "update",
                    "updater",
                    "crash",
                    "repair",
                    "helper",
                    "service"
                };

                string preferred = exeFiles
                    .Where(file =>
                    {
                        string fileName = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
                        return !badWords.Any(word => fileName.Contains(word));
                    })
                    .OrderByDescending(file => new FileInfo(file).Length)
                    .FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(preferred))
                {
                    return preferred;
                }

                return exeFiles.OrderByDescending(file => new FileInfo(file).Length).FirstOrDefault();
            }
            catch
            {
                return "";
            }
        }
    }

    public static class ProcessHelper
    {
        public static bool IsAppRunning(AppInfo app)
        {
            if (string.IsNullOrWhiteSpace(app.ExePath))
            {
                return false;
            }

            List<Process> processes = FindProcessesByApp(app);
            bool running = processes.Count > 0;

            foreach (Process process in processes)
            {
                process.Dispose();
            }

            return running;
        }

        public static int CloseApp(AppInfo app)
        {
            List<Process> processes = FindProcessesByApp(app);

            int closed = 0;

            foreach (Process process in processes)
            {
                try
                {
                    if (process.HasExited)
                    {
                        continue;
                    }

                    bool gracefulCloseSent = false;

                    try
                    {
                        if (process.MainWindowHandle != IntPtr.Zero)
                        {
                            gracefulCloseSent = process.CloseMainWindow();
                        }
                    }
                    catch
                    {
                        gracefulCloseSent = false;
                    }

                    if (gracefulCloseSent)
                    {
                        if (!process.WaitForExit(2500))
                        {
                            process.Kill();
                            process.WaitForExit(2000);
                        }
                    }
                    else
                    {
                        process.Kill();
                        process.WaitForExit(2000);
                    }

                    closed++;
                }
                catch
                {
                    // Algunos procesos protegidos requieren permisos de administrador.
                }
                finally
                {
                    process.Dispose();
                }
            }

            return closed;
        }

        private static List<Process> FindProcessesByApp(AppInfo app)
        {
            List<Process> matches = new List<Process>();

            if (string.IsNullOrWhiteSpace(app.ExePath))
            {
                return matches;
            }

            string exePath = "";

            try
            {
                exePath = Path.GetFullPath(app.ExePath);
            }
            catch
            {
                return matches;
            }

            string processName = Path.GetFileNameWithoutExtension(exePath);

            Process[] processes = Process.GetProcesses();

            foreach (Process process in processes)
            {
                try
                {
                    bool matchByPath = false;
                    bool matchByName = false;

                    try
                    {
                        string processFile = process.MainModule != null ? process.MainModule.FileName : "";

                        if (!string.IsNullOrWhiteSpace(processFile))
                        {
                            string fullProcessFile = Path.GetFullPath(processFile);

                            matchByPath = string.Equals(
                                fullProcessFile,
                                exePath,
                                StringComparison.OrdinalIgnoreCase
                            );
                        }
                    }
                    catch
                    {
                        // MainModule puede fallar por permisos.
                    }

                    matchByName = string.Equals(
                        process.ProcessName,
                        processName,
                        StringComparison.OrdinalIgnoreCase
                    );

                    if (matchByPath || matchByName)
                    {
                        matches.Add(process);
                    }
                    else
                    {
                        process.Dispose();
                    }
                }
                catch
                {
                    try
                    {
                        process.Dispose();
                    }
                    catch
                    {
                        // Ignorar error de liberación.
                    }
                }
            }

            return matches;
        }
    }
}
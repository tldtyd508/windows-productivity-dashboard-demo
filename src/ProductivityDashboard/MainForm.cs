using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ProductivityDashboard
{
    public class MainForm : Form
    {
        private readonly TaskStore _taskStore = new TaskStore();
        private readonly Logger _logger = new Logger("activity.log");
        private readonly Timer _focusTimer = new Timer();
        private readonly NotifyIcon _trayIcon;

        private DataGridView _taskGrid;
        private TextBox _titleInput;
        private ComboBox _priorityInput;
        private TextBox _memoBox;
        private Label _timerLabel;
        private Label _summaryLabel;
        private int _elapsedSeconds;
        private bool _allowExit;

        public MainForm()
        {
            Text = "Productivity Dashboard Demo";
            Width = 960;
            Height = 620;
            MinimumSize = new Size(860, 540);
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(BuildTabs());
            Controls.Add(BuildHeader());

            _focusTimer.Interval = 1000;
            _focusTimer.Tick += FocusTimer_Tick;

            _trayIcon = new NotifyIcon
            {
                Text = "Productivity Dashboard",
                Icon = SystemIcons.Application,
                Visible = true,
                ContextMenu = BuildTrayMenu()
            };
            _trayIcon.DoubleClick += delegate { ShowFromTray(); };

            Resize += MainForm_Resize;
            FormClosing += MainForm_FormClosing;

            LoadSampleData();
            RefreshTaskGrid();
            RefreshSummary();
        }

        private Control BuildHeader()
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(14, 10, 14, 8) };
            _summaryLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(Font.FontFamily, 10, FontStyle.Bold)
            };
            panel.Controls.Add(_summaryLabel);
            return panel;
        }

        private Control BuildTabs()
        {
            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildTasksTab());
            tabs.TabPages.Add(BuildFocusTab());
            tabs.TabPages.Add(BuildNotesTab());
            tabs.TabPages.Add(BuildAboutTab());
            return tabs;
        }

        private TabPage BuildTasksTab()
        {
            var page = new TabPage("Tasks");

            var editor = new Panel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(10) };
            _titleInput = new TextBox { Dock = DockStyle.Fill };
            _priorityInput = new ComboBox { Dock = DockStyle.Right, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            _priorityInput.Items.AddRange(new object[] { "High", "Normal", "Low" });
            _priorityInput.SelectedIndex = 1;

            var addButton = new Button { Text = "추가", Dock = DockStyle.Right, Width = 80 };
            var doneButton = new Button { Text = "완료", Dock = DockStyle.Right, Width = 80 };
            var exportButton = new Button { Text = "CSV 저장", Dock = DockStyle.Right, Width = 90 };

            addButton.Click += AddButton_Click;
            doneButton.Click += DoneButton_Click;
            exportButton.Click += ExportButton_Click;

            editor.Controls.Add(_titleInput);
            editor.Controls.Add(exportButton);
            editor.Controls.Add(doneButton);
            editor.Controls.Add(addButton);
            editor.Controls.Add(_priorityInput);

            _taskGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };
            _taskGrid.Columns.Add("Title", "할 일");
            _taskGrid.Columns.Add("Priority", "우선순위");
            _taskGrid.Columns.Add("CreatedAt", "등록일");
            _taskGrid.Columns.Add("Status", "상태");

            page.Controls.Add(_taskGrid);
            page.Controls.Add(editor);
            return page;
        }

        private TabPage BuildFocusTab()
        {
            var page = new TabPage("Focus Timer");
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(20) };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            _timerLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "00:00:00",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(Font.FontFamily, 34, FontStyle.Bold)
            };

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            var startButton = new Button { Text = "시작", Width = 90, Height = 34 };
            var pauseButton = new Button { Text = "일시정지", Width = 90, Height = 34 };
            var resetButton = new Button { Text = "초기화", Width = 90, Height = 34 };

            startButton.Click += delegate { _focusTimer.Start(); };
            pauseButton.Click += delegate { _focusTimer.Stop(); };
            resetButton.Click += delegate
            {
                _focusTimer.Stop();
                _elapsedSeconds = 0;
                UpdateTimerLabel();
            };

            buttons.Controls.Add(startButton);
            buttons.Controls.Add(pauseButton);
            buttons.Controls.Add(resetButton);

            var hint = new Label
            {
                Dock = DockStyle.Fill,
                Text = "업무 집중 시간을 기록하는 간단한 로컬 타이머입니다.",
                TextAlign = ContentAlignment.TopCenter
            };

            panel.Controls.Add(_timerLabel, 0, 0);
            panel.Controls.Add(buttons, 0, 1);
            panel.Controls.Add(hint, 0, 2);
            page.Controls.Add(panel);
            return page;
        }

        private TabPage BuildNotesTab()
        {
            var page = new TabPage("Notes");
            _memoBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10),
                Text = "오늘 메모\r\n- 회의 내용\r\n- 확인할 사항\r\n"
            };
            page.Controls.Add(_memoBox);
            return page;
        }

        private TabPage BuildAboutTab()
        {
            var page = new TabPage("About");
            var text = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Font = new Font(Font.FontFamily, 10),
                Text =
                    "Productivity Dashboard Demo\r\n\r\n" +
                    "범용 Windows 업무 유틸리티 포트폴리오입니다.\r\n\r\n" +
                    "- 할 일 등록/완료 처리\r\n" +
                    "- 우선순위와 상태 목록 표시\r\n" +
                    "- 집중 타이머\r\n" +
                    "- 업무 메모\r\n" +
                    "- CSV 내보내기\r\n" +
                    "- 시스템 트레이 숨김과 중복 실행 방지\r\n\r\n" +
                    ".NET Framework 4.0 WinForms 기준으로 작성되어 구형 Windows 개발 환경에서도 구조를 설명하기 쉽습니다.\r\n"
            };
            page.Controls.Add(text);
            return page;
        }

        private ContextMenu BuildTrayMenu()
        {
            var menu = new ContextMenu();
            menu.MenuItems.Add("열기", delegate { ShowFromTray(); });
            menu.MenuItems.Add("종료", delegate
            {
                _allowExit = true;
                _trayIcon.Visible = false;
                Application.Exit();
            });
            return menu;
        }

        private void LoadSampleData()
        {
            _taskStore.Add("견적서 초안 작성", "High");
            _taskStore.Add("클라이언트 회의록 정리", "Normal");
            _taskStore.Add("주간 업무 리포트 확인", "Low");
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var title = _titleInput.Text.Trim();
            if (title.Length == 0) return;

            _taskStore.Add(title, _priorityInput.Text);
            _titleInput.Text = "";
            _logger.Write("Task added: " + title);
            RefreshTaskGrid();
            RefreshSummary();
        }

        private void DoneButton_Click(object sender, EventArgs e)
        {
            if (_taskGrid.SelectedRows.Count == 0) return;
            var index = _taskGrid.SelectedRows[0].Index;
            _taskStore.MarkDone(index);
            _logger.Write("Task completed: row " + index);
            RefreshTaskGrid();
            RefreshSummary();
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            var path = CsvExporter.Export("tasks.csv", _taskStore.Items);
            _logger.Write("CSV exported: " + path);
            MessageBox.Show("CSV 파일을 저장했습니다.\r\n" + path, "Export");
        }

        private void RefreshTaskGrid()
        {
            _taskGrid.Rows.Clear();
            foreach (var item in _taskStore.Items)
            {
                _taskGrid.Rows.Add(item.Title, item.Priority, item.CreatedAt.ToString("yyyy-MM-dd HH:mm"), item.IsDone ? "완료" : "진행중");
            }
        }

        private void RefreshSummary()
        {
            _summaryLabel.Text = string.Format(
                "오늘의 업무: 전체 {0}개 / 완료 {1}개 / 진행중 {2}개",
                _taskStore.Count,
                _taskStore.DoneCount,
                _taskStore.OpenCount);
        }

        private void FocusTimer_Tick(object sender, EventArgs e)
        {
            _elapsedSeconds++;
            UpdateTimerLabel();
        }

        private void UpdateTimerLabel()
        {
            var time = TimeSpan.FromSeconds(_elapsedSeconds);
            _timerLabel.Text = time.ToString();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_allowExit && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }

            _trayIcon.Visible = false;
        }

        private void ShowFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }
    }
}

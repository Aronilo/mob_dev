namespace wfaFileExplorer
{
    public partial class Form1 : Form
    {
        private string curDir;

        public string CurDir
        {
            get => curDir; private set
            {
                curDir = value;
                edDir.Text = curDir;
            }
        }

        public string SelectItem { get; private set; }

        public Form1()
        {
            InitializeComponent();

            //buBack.Click
            //buForward.Click
            buUp.Click += (s, e) => LoadDir(Directory.GetParent(CurDir).ToString());
            edDir.KeyDown += EdDir_KeyDown;
            buDirSelect.Click += buDirSelect_Click;


            lv.ItemSelectionChanged += Lv_ItemSelectionChanged;
            lv.DoubleClick += Lv_DoubleClick;

            //edDir.Click
            //buDirSelect.Click

            //CurDir = "D:/";
            CurDir = Directory.GetCurrentDirectory();
            LoadDir(CurDir);
        }

        private void Lv_DoubleClick(object? sender, EventArgs e)
        {
            LoadDir(SelectItem);
        }

        private void EdDir_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadDir(edDir.Text);
            }
        }

        private void Lv_ItemSelectionChanged(object? sender, ListViewItemSelectionChangedEventArgs e)
        {
            SelectItem = Path.Combine(CurDir, e.Item.Text);
            
            RefreshStatus();

        }

        private void RefreshStatus()
        {
            laStatus.Text = $"Элементов: {lv.Items.Count}, Выбрано: {lv.SelectedItems.Count}";
        }

        private void buDirSelect_Click(object? sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadDir(dialog.SelectedPath);
            }
        }

        private void LoadDir(string newDir)
        {
            DirectoryInfo directoryInfo = new(newDir);
            lv.BeginUpdate();
            lv.Items.Clear();
            foreach (var item in directoryInfo.GetDirectories())
            {
                lv.Items.Add(item.Name, 0);
            }
            foreach (var item in directoryInfo.GetFiles())
            {
                lv.Items.Add(item.Name, 1);
            }
            lv.EndUpdate();

            CurDir = newDir;
        }

    }
}
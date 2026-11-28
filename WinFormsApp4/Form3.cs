
namespace WinFormsApp4
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

 

        private const string ImageFilter = "Зображення|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Усі файли|*.*";
        private const string TextFilter = "Текстові файли|*.txt|Усі файли|*.*";

        private void openPictureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = ImageFilter;
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Копія зображення: файл не лишається заблокованим, а попередня
                // картинка звільняється.
                using var loaded = Image.FromFile(openFileDialog1.FileName);
                var old = pictureBox1.Image;
                pictureBox1.Image = new Bitmap(loaded);
                old?.Dispose();
            }
            catch (Exception ex) when (ex is IOException or OutOfMemoryException or ArgumentException or UnauthorizedAccessException)
            {
                // Раніше не-картинка (наприклад, .txt) аварійно закривала програму.
                MessageBox.Show(this, "Не вдалося відкрити зображення:\n" + ex.Message, "Load Picture",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = TextFilter;
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                textBox1.Text = File.ReadAllText(openFileDialog1.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Не вдалося прочитати файл:\n" + ex.Message, "Load Text",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

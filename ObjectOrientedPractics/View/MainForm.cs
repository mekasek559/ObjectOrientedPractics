using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            var item = new Item();
            item.Name = "Sigarets";
            var someString = item.Name;

            MessageBox.Show(item.Cost);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

}

namespace FormsLB6Point
{
    public partial class Form1 : Form
    {
        private Point p1 = new Point();
        private Point p2;
        public Form1()
        {
            InitializeComponent();
            p1.X = 10;
            p1.Y = 7;

            p2.X = 4;
            p2.Y = 6;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = p1.PrintCoordinates();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = p2.PrintCoordinates();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            p1.Move(5, -3);
            label1.Text = p1.PrintCoordinates();
        }
    }
}

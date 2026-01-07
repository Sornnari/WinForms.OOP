namespace WinForms.OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //TextShape triangle = new TextShape();
            //triangle.letter = "x";
            //triangle.height = 9;
            TextShape triangle = new TextShape(0, 9);
            triangle.letter = "x";
            triangle.DrawTriangle();
            textBox1.Text = triangle.result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TextShape triangle = new TextShape(5, 7);
            triangle.letter = "0";
            triangle.DrawRectangle();
            textBox1.Text = rectangle.result;
        }
    }
}

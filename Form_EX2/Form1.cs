namespace Form_EX2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Btn_Temp_Click(object sender, EventArgs e)
        {
            int cel = int.Parse(Txt_valor.Text);
            PB_Faren.Value = (9 / 5 * cel) + 32;
            int far = ((9 / 5 * cel) + 32);
            LB_Far.Text = far.ToString();
            PB_Kelvin.Value = cel + 273;
            LB_Kelvin.Text = (cel + 273).ToString();

        }

        private void Btn_sair_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

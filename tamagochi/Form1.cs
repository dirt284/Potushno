using System.Timers;
using System.Timers;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
namespace tamagochi
{

    public partial class Form1 : Form
    {
        System.Timers.Timer myTimer = new System.Timers.Timer(6000);
        public Form1()
        {
            InitializeComponent();
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = energy;
            progressBar2.Minimum = 0;
            progressBar2.Maximum = 100;
            progressBar2.Value = fun;
            progressBar3.Minimum = 0;
            progressBar3.Maximum = 100;
            progressBar3.Value = eat;
        }
        int energy = 50, fun = 50, eat = 50;
        private object Timer4;
        public int check()
        {
            if(energy < 0)
            {
                energy = 0;
                MessageBox.Show("Капітан Потужно втомився і не може робити подвиги. Ви стали зрадником!");
                Close();
            }
            else if (energy > 100)
            {
                energy = 100;
            }
            if (fun < 0)
            {
                fun = 0;
                MessageBox.Show("Капітан Потужно з нудьги спалив вашу хату!");
                Close();
            }
            else if (fun > 100)
            {
                fun = 100;
            }
            if (eat < 0)
            {
                eat = 0;
            }
            else if (eat > 100)
            {
                eat = 100;
                MessageBox.Show("Капітан Потужно з голоду з'їв весь ваш запас борщу і вареників!");
                Close();
            }
            return energy;
            return fun;
            return eat;  
        }
       
        private void button3_Click(object sender, EventArgs e)
        {
            energy = energy + 40;
            fun = fun - 40;
            eat = eat + 30;
            check();
            progressBar1.Value = energy;
            progressBar2.Value = fun;
            progressBar3.Value = eat;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            energy = energy - 40;
            fun = fun + 40;
            eat = eat + 40;
            check();
            progressBar1.Value = energy;
            progressBar2.Value = fun;
            progressBar3.Value = eat;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            energy = energy + 20;
            fun = fun + 10;
            eat = eat + 50;
            check();
            progressBar1.Value = energy;
            progressBar2.Value = fun;
            progressBar3.Value = eat;
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            energy = energy - 5;
            fun = fun - 5;
            eat = eat + 5;
            check();
            progressBar1.Value = energy;
            progressBar2.Value = fun;
            progressBar3.Value = eat;
            timer4.Enabled = false;
            timer4.Enabled = true;   
        }
    }

}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace amora_it202wm_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double[] preScores = { double.Parse(txtA1Score.Text), double.Parse(txtA2Score.Text), double.Parse(txtS1Score.Text),
                               double.Parse(txtS2Score.Text), double.Parse(txtR1Score.Text), double.Parse(txtR2Score.Text) };
                double[] preTotal = { double.Parse(txtA1Total.Text), double.Parse(txtA2Total.Text), double.Parse(txtS1Total.Text),
                              double.Parse(txtS2Total.Text), double.Parse(txtR1Total.Text), double.Parse(txtR2Total.Text) };
                for (int i = 0; i < preScores.Length; i++)
                {
                    if (preScores[i] > preTotal[i] || preScores[i] < 0 || preTotal[i] <= 0)
                    {
                        MessageBox.Show("Invalid Class Performance input");
                        return;
                    }
                    preScores[i] = (preScores[i] / preTotal[i]) * 60 + 40;
                }
                double classPerfPre = 0;
                for (int i = 0; i < preScores.Length; i++) classPerfPre += preScores[i];
                classPerfPre /= preScores.Length;

                double[] quizScores = { double.Parse(txtQ1Score.Text), double.Parse(txtQ2Score.Text), double.Parse(txtQ3Score.Text) };
                double[] quizTotal = { double.Parse(txtQ1Total.Text), double.Parse(txtQ2Total.Text), double.Parse(txtQ3Total.Text) };
                for (int i = 0; i < quizScores.Length; i++)
                {
                    if (quizScores[i] > quizTotal[i] || quizScores[i] < 0 || quizTotal[i] <= 0)
                    {
                        MessageBox.Show("Invalid Quiz input");
                        return;
                    }
                    quizScores[i] = (quizScores[i] / quizTotal[i]) * 60 + 40;
                }
                double quizzesPre = (quizScores[0] + quizScores[1] + quizScores[2]) / 3;

                double[] labScores = { double.Parse(txtLab1Score.Text), double.Parse(txtLab2Score.Text),
                               double.Parse(txtLab3Score.Text), double.Parse(txtLab4Score.Text) };
                double[] labTotal = { double.Parse(txtLab1Total.Text), double.Parse(txtLab2Total.Text),
                              double.Parse(txtLab3Total.Text), double.Parse(txtLab4Total.Text) };
                for (int i = 0; i < labScores.Length; i++)
                {
                    if (labScores[i] > labTotal[i] || labScores[i] < 0 || labTotal[i] <= 0)
                    {
                        MessageBox.Show("Invalid Lab input");
                        return;
                    }
                    labScores[i] = (labScores[i] / labTotal[i]) * 60 + 40;
                }
                double labPre = 0;
                for (int i = 0; i < labScores.Length; i++) labPre += labScores[i];
                labPre /= labScores.Length;

                double le1 = (double.Parse(txtLE1Score.Text) / double.Parse(txtLE1Total.Text)) * 60 + 40;
                double le2 = (double.Parse(txtLE2Score.Text) / double.Parse(txtLE2Total.Text)) * 60 + 40;
                double labExamPre = (le1 + le2) / 2;

                double midExam = (double.Parse(txtMidExamScore.Text) / double.Parse(txtMidExamTotal.Text)) * 60 + 40;

                double prelim = (classPerfPre * 0.10) + (labPre * 0.10) + (quizzesPre * 0.20) + (labExamPre * 0.20) + (midExam * 0.40);
                txtPrelim.Text = prelim.ToString("F2");

                double midterm = prelim;
                txtMidterm.Text = midterm.ToString("F2");

                double finalProj = (double.Parse(txtPresScore.Text) / double.Parse(txtPresTotal.Text)) * 60 + 40;
                double manuscript = (double.Parse(txtManScore.Text) / double.Parse(txtManTotal.Text)) * 60 + 40;
                double finalProjectAvg = (finalProj + manuscript) / 2;

                double finalExam = (double.Parse(txtFinalExamScore.Text) / double.Parse(txtFinalExamTotal.Text)) * 60 + 40;

                double classPerfFinal = classPerfPre;
                double labFinal = labPre;
                double quizzesFinal = quizzesPre;

                double finals = (classPerfFinal * 0.05) + (labFinal * 0.10) + (quizzesFinal * 0.20) + (finalProjectAvg * 0.25) + (finalExam * 0.40);
                txtFinals.Text = finals.ToString("F2");

                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);
                txtFinalGrade.Text = finalGrade.ToString("F2");
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox) ((TextBox)c).Text = "";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

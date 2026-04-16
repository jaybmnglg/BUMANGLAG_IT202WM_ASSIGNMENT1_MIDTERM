using System;
using System.Windows.Forms;

namespace BUMANGLAG_IT202WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtPLGrade.ReadOnly = true;
            txxtMTGrade.ReadOnly = true;
            txtFNGrade.ReadOnly = true;
            txtOverallGrade.ReadOnly = true;
        }

        // ========== calculate button ==========
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // compute prelim grade
                double prelimGrade = CalculatePrelimGrade();
                txtPLGrade.Text = prelimGrade.ToString("F2");

                // compute midterm grade
                double midtermGrade = CalculateMidtermGrade();
                txxtMTGrade.Text = midtermGrade.ToString("F2");

                // compute finals grade
                double finalsGrade = CalculateFinalsGrade();
                txtFNGrade.Text = finalsGrade.ToString("F2");

                // compute overall final grade
                double finalGrade = (prelimGrade * 0.33) + (midtermGrade * 0.33) + (finalsGrade * 0.33);
                txtOverallGrade.Text = finalGrade.ToString("F2");
            }
            catch (FormatException ex)
            {
                MessageBox.Show("invalid number format detected. please enter valid numbers only.\n\nerror: " + ex.Message,
                    "format error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show("division by zero error. please ensure total score is not zero.\n\nerror: " + ex.Message,
                    "calculation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("an unexpected error occurred: " + ex.Message,
                    "calculation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== clear button ==========
        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("are you sure you want to clear all input fields and calculated grades?",
                "clear confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                // clear all prelim textboxes
                TextBox[] prelimTextBoxes = {
                    txtAss1PL, txtAss2PL, txtSW1PL, txtSW2PL, txtRec1PL, txtRec2PL,
                    txtLab1PL, txtLab2PL, txtLab3PL, txtLab4PL,
                    txtQuiz1PL, txtQuiz2PL, txtQuiz3PL,
                    txtLabExam1PL, txtLabExam2PL,
                    txtPrelimExam
                };

                for (int i = 0; i < prelimTextBoxes.Length; i++)
                {
                    prelimTextBoxes[i].Clear();
                }

                // clear all midterm textboxes
                TextBox[] midtermTextBoxes = {
                    txtAss1MT, txtAss2MT, txtSW1MT, txtSW2MT, txtRec1MT, txtRec2MT,
                    txtLab1MT, txtLab2MT, txtLab3MT, txtLab4MT,
                    txtQuiz1MT, txtQuiz2MT, txtQuiz3MT,
                    txtLabExam1MT, txtLabExam2MT,
                    txtMidtermExam
                };

                for (int i = 0; i < midtermTextBoxes.Length; i++)
                {
                    midtermTextBoxes[i].Clear();
                }

                // clear all finals textboxes
                TextBox[] finalsTextBoxes = {
                    txtAss1FN, txtAss2FN, txtSW1FN, txtSW2FN, txtRec1FN, txtRec2FN,
                    txtLab1FN, txtLab2FN, txtLab3FN, txtLab4FN,
                    txtQuiz1FN, txtQuiz2FN, txtQuiz3FN,
                    txtPresentation, txtManuscript,
                    txtFinalExam
                };

                for (int i = 0; i < finalsTextBoxes.Length; i++)
                {
                    finalsTextBoxes[i].Clear();
                }

                // clear grade display textboxes
                txtPLGrade.Clear();
                txxtMTGrade.Clear();
                txtFNGrade.Clear();
                txtOverallGrade.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error while clearing: " + ex.Message, "clear error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== exit button ==========
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("are you sure you want to exit?", "exit confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ========== prelim grade computation ==========
        private double CalculatePrelimGrade()
        {
            // class performance scores
            double ass1 = ComputeScore(txtAss1PL, "assignment 1", 100);
            double ass2 = ComputeScore(txtAss2PL, "assignment 2", 100);
            double sw1 = ComputeScore(txtSW1PL, "seatwork 1", 100);
            double sw2 = ComputeScore(txtSW2PL, "seatwork 2", 100);
            double rec1 = ComputeScore(txtRec1PL, "recitation 1", 100);
            double rec2 = ComputeScore(txtRec2PL, "recitation 2", 100);

            // class performance average
            double classPerformance = (ass1 + ass2 + sw1 + sw2 + rec1 + rec2) / 6;

            // laboratory exercise
            double lab1 = ComputeScore(txtLab1PL, "laboratory 1", 100);
            double lab2 = ComputeScore(txtLab2PL, "laboratory 2", 100);
            double lab3 = ComputeScore(txtLab3PL, "laboratory 3", 100);
            double lab4 = ComputeScore(txtLab4PL, "laboratory 4", 100);

            // laboratory exercise average
            double labExercise = (lab1 + lab2 + lab3 + lab4) / 4;

            // quizzes scores
            double quiz1 = ComputeScore(txtQuiz1PL, "quiz 1", 100);
            double quiz2 = ComputeScore(txtQuiz2PL, "quiz 2", 100);
            double quiz3 = ComputeScore(txtQuiz3PL, "quiz 3", 100);

            // quizzes average
            double quizzes = (quiz1 + quiz2 + quiz3) / 3;

            // lab exam scores
            double labExam1 = ComputeScore(txtLabExam1PL, "lab exam 1", 100);
            double labExam2 = ComputeScore(txtLabExam2PL, "lab exam 2", 100);

            // lab exam average
            double labExam = (labExam1 + labExam2) / 2;

            // get written exam with percentage conversion
            double writtenExam = ComputeScore(txtPrelimExam, "prelim exam", 100);

            // prelim total formula
            double prelimGrade = (classPerformance * 0.10) +
                                 (labExercise * 0.10) +
                                 (quizzes * 0.20) +
                                 (labExam * 0.20) +
                                 (writtenExam * 0.40);

            return prelimGrade;
        }

        // ========== midterm grade computation ==========
        private double CalculateMidtermGrade()
        {
            // class performance scores
            double ass1 = ComputeScore(txtAss1MT, "assignment 1", 100);
            double ass2 = ComputeScore(txtAss2MT, "assignment 2", 100);
            double sw1 = ComputeScore(txtSW1MT, "seatwork 1", 100);
            double sw2 = ComputeScore(txtSW2MT, "seatwork 2", 100);
            double rec1 = ComputeScore(txtRec1MT, "recitation 1", 100);
            double rec2 = ComputeScore(txtRec2MT, "recitation 2", 100);

            // class performance average
            double classPerformance = (ass1 + ass2 + sw1 + sw2 + rec1 + rec2) / 6;

            // laboratory exercise scores
            double lab1 = ComputeScore(txtLab1MT, "laboratory 1", 100);
            double lab2 = ComputeScore(txtLab2MT, "laboratory 2", 100);
            double lab3 = ComputeScore(txtLab3MT, "laboratory 3", 100);
            double lab4 = ComputeScore(txtLab4MT, "laboratory 4", 100);

            // laboratory exercise average
            double labExercise = (lab1 + lab2 + lab3 + lab4) / 4;

            // quizzes scores
            double quiz1 = ComputeScore(txtQuiz1MT, "quiz 1", 100);
            double quiz2 = ComputeScore(txtQuiz2MT, "quiz 2", 100);
            double quiz3 = ComputeScore(txtQuiz3MT, "quiz 3", 100);

            // quizzes average
            double quizzes = (quiz1 + quiz2 + quiz3) / 3;

            // lab exam scores
            double labExam1 = ComputeScore(txtLabExam1MT, "lab exam 1", 100);
            double labExam2 = ComputeScore(txtLabExam2MT, "lab exam 2", 100);

            // lab exam average
            double labExam = (labExam1 + labExam2) / 2;

            // written exam
            double writtenExam = ComputeScore(txtMidtermExam, "midterm exam", 100);

            // midterm total formula
            double midtermGrade = (classPerformance * 0.10) +
                                  (labExercise * 0.10) +
                                  (quizzes * 0.20) +
                                  (labExam * 0.20) +
                                  (writtenExam * 0.40);

            return midtermGrade;
        }

        // ========== finalssss grade computation ==========
        private double CalculateFinalsGrade()
        {
            // class performance scores
            double ass1 = ComputeScore(txtAss1FN, "assignment 1", 100);
            double ass2 = ComputeScore(txtAss2FN, "assignment 2", 100);
            double sw1 = ComputeScore(txtSW1FN, "seatwork 1", 100);
            double sw2 = ComputeScore(txtSW2FN, "seatwork 2", 100);
            double rec1 = ComputeScore(txtRec1FN, "recitation 1", 100);
            double rec2 = ComputeScore(txtRec2FN, "recitation 2", 100);

            // class performance average
            double classPerformance = (ass1 + ass2 + sw1 + sw2 + rec1 + rec2) / 6;

            // laboratory exercise scores
            double lab1 = ComputeScore(txtLab1FN, "laboratory 1", 100);
            double lab2 = ComputeScore(txtLab2FN, "laboratory 2", 100);
            double lab3 = ComputeScore(txtLab3FN, "laboratory 3", 100);
            double lab4 = ComputeScore(txtLab4FN, "laboratory 4", 100);

            // laboratory exercise average
            double labExercise = (lab1 + lab2 + lab3 + lab4) / 4;

            // quizzes scores
            double quiz1 = ComputeScore(txtQuiz1FN, "quiz 1", 100);
            double quiz2 = ComputeScore(txtQuiz2FN, "quiz 2", 100);
            double quiz3 = ComputeScore(txtQuiz3FN, "quiz 3", 100);

            // quizzes average
            double quizzes = (quiz1 + quiz2 + quiz3) / 3;

            // final project scores
            double presentation = ComputeScore(txtPresentation, "presentation", 100);
            double manuscript = ComputeScore(txtManuscript, "manuscript", 100);

            // final project average
            double finalProject = (presentation + manuscript) / 2;

            // written exam
            double writtenExam = ComputeScore(txtFinalExam, "final exam", 100);

            // finals total formula
            double finalsGrade = (classPerformance * 0.05) +
                                 (labExercise * 0.10) +
                                 (quizzes * 0.20) +
                                 (finalProject * 0.25) +
                                 (writtenExam * 0.40);

            return finalsGrade;
        }

        // ========== convert scores ==========
        // percentage = (score / total) * 60 + 40
        private double ComputeScore(TextBox textBox, string fieldName, int total)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                return 0;
            }
            else
            {
                try
                {
                    double score = Convert.ToDouble(textBox.Text);

                    if (score < 0)
                    {
                        MessageBox.Show($"{fieldName} cannot be negative. using 0 instead.",
                            "validation warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return 0;
                    }
                    else if (score > total)
                    {
                        MessageBox.Show($"{fieldName} cannot be greater than {total}. using {total} instead.",
                            "validation warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return ((double)total / total) * 60 + 40;
                    }
                    else
                    {
                        // formula: (score / total) * 60 + 40
                        double computedScore = (score / total) * 60 + 40;
                        return computedScore;
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show($"invalid input for {fieldName}. please enter a valid number. using 0 instead.",
                        "input error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 0;
                }
                catch (DivideByZeroException)
                {
                    MessageBox.Show($"total for {fieldName} cannot be zero.",
                        "calculation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 0;
                }
            }
        }
    }
}
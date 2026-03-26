using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace QUIZ_APPLICATION
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private List<questionbank> QnBank;
        private int currentQuestionindex;
        private int score;

        private DispatcherTimer timer;
        private int timeleft;
        public MainPage()
        {
            this.InitializeComponent();
            loadmyQuestiontothedatasource();
            setmyQuestionstothedatasource();
            
           
           
        }

        private void loadmyQuestiontothedatasource()
        {
            QnBank = new List<questionbank>()
            {
                new questionbank()
                {
                    QuestionTextSource="What is the staple food of Baganda",
                    Option1source="Nang Nang",
                    Option2source="Matooke",
                    Option3source="Posho",
                    Option4source="rice",
                    CorrectAnswerIndexSource=2
                },
                new questionbank()
                {
                    QuestionTextSource = "Who was the first on earth",
                    Option1source = "benson",
                    Option2source = "adam",
                    Option3source = "menad",
                    Option4source = "erric",
                    CorrectAnswerIndexSource = 1
                },
                new questionbank()
                {
                     QuestionTextSource="What was the first school in Uganda",
                    Option1source="SMACK",
                    Option2source="NAMILYANGO",
                    Option3source="MWIRI",
                    Option4source="TURKISH",
                    CorrectAnswerIndexSource=2
                },
                new questionbank()
                {
                     QuestionTextSource="Who was the first president",
                    Option1source="museveni",
                    Option2source="mao",
                    Option3source="kyagulani",
                    Option4source="besigye",
                    CorrectAnswerIndexSource=4
                }


                };
        }



        private void setmyQuestionstothedatasource()
        {
            if (currentQuestionindex < QnBank.Count)
            {
                var currentQuestion = QnBank[currentQuestionindex];
                Questiontextblock.Text = currentQuestion.QuestionTextSource;
                option1radiobutton.Content = currentQuestion.Option1source;
                option2radiobutton.Content = currentQuestion.Option2source;
                option3radiobutton.Content = currentQuestion.Option3source;
                option4radiobutton.Content = currentQuestion.Option4source;

                timeleft = 10;
                timer = new DispatcherTimer();
                //set the timer tick event handler for every second//
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += Timer_Tick;
                timer.Start();
                    
            }
            else
            {
                Questiontextblock.Text = "Man quiz is completed";
                option1radiobutton.Visibility = Visibility.Collapsed;
                option2radiobutton.Visibility = Visibility.Collapsed;
                option3radiobutton.Visibility = Visibility.Collapsed;
                option4radiobutton.Visibility = Visibility.Collapsed;
                submitbutton.Visibility = Visibility.Collapsed;
              
                ResultTextBox.Text = $"Your final score is:{score}/{QnBank.Count}";
            }

        }

        private void Timer_Tick(object sender, object e)
        {
            timeleft--;
            txttimerbox.Text = $"Time left:{timeleft} seconds";
            if (timeleft <= 0)
            {
                timer.Stop();
                currentQuestionindex++;
                setmyQuestionstothedatasource();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
          if(option1radiobutton.IsChecked == false &&
                option2radiobutton.IsChecked==false&&
                option3radiobutton.IsChecked==false&&
                option4radiobutton.IsChecked==false)
            {
                return;
            }
          var currentQuestion = QnBank[currentQuestionindex] ;
            var correctAnswer = currentQuestion.CorrectAnswerIndexSource ;
            if(option1radiobutton.IsChecked == true && correctAnswer==1 ||
                option2radiobutton.IsChecked==true && correctAnswer==2 ||
                option3radiobutton.IsChecked==true &&  correctAnswer==3 ||
                option4radiobutton.IsChecked==true &&correctAnswer==4 )
                {
                score++;
                ResultTextBox.Text = "Man,your answer is correct";
                timer.Stop();
            }
            else
            {
                ResultTextBox.Text = "Sorry,your answer is wrong";
                timer.Stop();
            }
            currentQuestionindex++;
            setmyQuestionstothedatasource();
        }
    }
}

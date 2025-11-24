using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnProgress_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                for (int i = 0; i <= 100; i++)
                {
                    Dispatcher.Invoke(() => ProgressBar1.Value = i);
                    Thread.Sleep(50);
                }
            });
        }

        private void BtnHighPriority_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                Thread t = new Thread(() =>
                {
                    for (int i = 1; i <= 100; i++)
                    {
                        Dispatcher.Invoke(() => ProgressBar1.Value = i);
                        Thread.Sleep(30);
                        if (i == 50) Thread.CurrentThread.Priority = ThreadPriority.Highest;
                    }
                });
                t.Priority = ThreadPriority.Lowest;
                t.Start();
                t.Join();
            });
        }

        private void BtnWrongUI_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    ProgressBar1.Value = 50;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            });
        }

        private void BtnThreeThreads_Click(object sender, RoutedEventArgs e)
        {
            Thread t1 = new Thread(() => CountThread(TxtThread1));
            Thread t2 = new Thread(() => CountThread(TxtThread2));
            Thread t3 = new Thread(() => CountThread(TxtThread3));

            t1.Priority = ThreadPriority.Lowest;
            t2.Priority = ThreadPriority.Normal;
            t3.Priority = ThreadPriority.Highest;

            t1.Start();
            t2.Start();
            t3.Start();

            Task.Run(() =>
            {
                t1.Join();
                t2.Join();
                t3.Join();

                Dispatcher.Invoke(() =>
                {
                    TxtThread1.Text += " (Готово)";
                    TxtThread2.Text += " (Готово)";
                    TxtThread3.Text += " (Готово)";
                });
            });
        }

        private void CountThread(System.Windows.Controls.TextBlock txt)
        {
            for (int i = 1; i <= 100; i++)
            {
                Dispatcher.Invoke(() => txt.Text = $"{txt.Name}: {i}");
                Thread.Sleep(100);
            }
        }
    }
}

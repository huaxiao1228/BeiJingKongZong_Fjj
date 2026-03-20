using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Hnbc.Tools.Fpeng;
using System.Threading;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System.Windows.Media.Animation;
using Hnbc.SSMain.Common;
using System.Net;
using System.Windows.Controls.Primitives;
using VirtualKeyboard.Letter;

namespace Hnbc.SSMain
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class LoginView : Window, ILogin
    {

        private System.Timers.Timer timer = null;

        /// <summary>
        /// 指纹登录次数
        /// </summary>
        private int Index = 0;
        /// <summary>
        /// 指纹是否已经输入
        /// </summary>
        private bool IsfgInput = false;
        /// <summary>
        /// 显示信息
        /// </summary>
        private string Msg { set; get; }

        //字符串
        private byte[] refstr;
        private byte[] matstr;

        public string RegisterData { get; set; }

        /// <summary>
        /// 主窗体
        /// </summary>
        public MainView MainForm { set; get; }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public LoginView(MainView minWindow)
        {
            InitializeComponent();


            txtLoginName.Focus();
            KeyUp += new KeyEventHandler(LoginView_KeyUp);

            MainForm = minWindow;

            refstr = new Byte[512];
            matstr = new Byte[512];

            timer = new System.Timers.Timer(250);
            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
            timer.Enabled = true;

            //启动定时器
            //timer.Start();
            ////先打开设备
            //// OpenDevice();
            //Thread t = new Thread(OpenDevice);
            //t.IsBackground = true;
            //t.Start();

            // MainToolUtil.SetDoubleAnimation(BtnLogin, (Color)ColorConverter.ConvertFromString("#FF7bbfea"), Colors.Red);

            // this.txtLoginName.Focus();
            BtnCancle.Focus();
        }





        /// <summary>
        /// 按键处理：按enter键为登陆
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void LoginView_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (txtLoginName.IsFocused)
                {
                    txtLoginName.Focus();
                    return;
                }
                if (txtLoginPwd.IsFocused)
                {
                    BtnLogin_Click(sender, e);
                }
            }
        }

        bool IsRegister = false;
        public void OpenDevice()
        {
            Fpengine.CloseDevice();
            if (Fpengine.OpenDevice(0, 0, 0) == 1)
            {
                if (Fpengine.LinkDevice() == 1)
                {
                    UpdateMessage("设备打开成功");
                    Fpengine.SetTimeOut(30);
                    if (IsRegister)
                    {
                        Fpengine.EnrolFpChar();
                    }
                    else
                    {
                        Fpengine.GenFpChar();
                    }

                    if (Msg == null)
                    {
                        UpdateMessage("请录入指纹");
                    }

                    timer.Enabled = true;
                }
                else
                {
                    UpdateMessage("打开设备失败");
                    timer.Enabled = false;
                }
            }
            else
            {
                UpdateMessage("打开设备失败");
                timer.Enabled = false;
            }
        }


        /// <summary>
        /// 此函数定时器时间，200毫秒执行一次
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            int type = Fpengine.GetWorkMsg();
            int rm = Fpengine.GetRetMsg();
            Fpengine.SetTimeOut(30);
            switch (type)
            {
                case Fpengine.FPM_DEVICE:
                    UpdateMessage("设备未打开");
                    break;
                case Fpengine.FPM_PLACE:
                    if (IsfgInput)
                    {
                        switch (Index)
                        {
                            case 2:
                                Msg = "请录入指纹";
                                break;
                            case 1:
                                Msg = "请再次录入指纹";
                                break;
                            default:
                                Msg = "请录入指纹";
                                break;
                        }
                        UpdateMessage(Msg);
                        Index--;
                    }
                    else
                    {
                        UpdateMessage(Msg);
                    }
                    break;
                case Fpengine.FPM_LIFT:
                    UpdateMessage("请抬起手指");
                    break;
                case Fpengine.FPM_TIMEOUT:
                    UpdateMessage("等待超时");
                    timer.Enabled = false;
                    break;
                case Fpengine.FPM_CAPTURE:
                    //采集图像
                    break;
                case Fpengine.FPM_ENROLL:
                    {
                        if (rm == 1)
                        {
                            UpdateMessage("登记指纹模版成功", true);
                            Fpengine.GetFpStrByGen(ref refstr[0]);
                            RegisterData = Convert.ToBase64String(refstr);
                            timer.Enabled = false;
                        }
                        else
                        {
                            UpdateMessage("登记指纹模版失败", true);
                        }
                        timer.Enabled = false;
                    }
                    break;
                case Fpengine.FPM_GENCHAR:
                    if (rm == 1)
                    {
                        UpdateMessage("采集特征点成功", false);
                        Fpengine.GetFpStrByGen(ref matstr[0]);

                        MSysFramUser sysFramUser = SysHcgMain.ComparisonFpengin(matstr);
                        if (sysFramUser != null) //匹配成功
                        {

                            this.Dispatcher.BeginInvoke((Action)delegate
                            {
                                txtLoginName.Text = sysFramUser.LoginName;
                                txtLoginPwd.Password = PasswordEncryption.Instance.Decode(sysFramUser.PWD);

                                string mssages = "";
                                if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
                                {
                                    OwnerUser.Instance.CurrentLoginUser = sysFramUser;
                                    OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
                                    OwnerUser.Instance.UserLoginTempI = sysFramUser;
                                    OwnerUser.Instance.UserLoginTempII = sysFramUser;
                                    //登录成功
                                    timer.Stop();
                                    timer.Enabled = false;
                                    timer.Close();
                                    try
                                    {
                                        //this.DialogResultEx = true;
                                        this.DialogResult = true;
                                        Close();
                                    }
                                    catch
                                    {

                                        timer.Enabled = true;
                                        timer.Start();
                                        UpdateMessage("DialogResult 失败", true);
                                    }
                                }
                                else
                                {
                                    UpdateMessage(mssages);
                                    Fpengine.SetTimeOut(30);
                                    Fpengine.GenFpChar();
                                    timer.Enabled = true;
                                }

                            });
                        }
                        else
                        {
                            //在此处准备验证，登录验证
                            UpdateMessage("请再次验证指纹,或直接输入用户与密码", true);
                            Fpengine.SetTimeOut(30);
                            Fpengine.GenFpChar();
                            timer.Enabled = true;
                        }

                    }
                    else
                    {
                        UpdateMessage("采集特征点失败", false);
                        timer.Enabled = false;

                    }


                    break;
                case Fpengine.FPM_NEWIMAGE:
                    //显示图片
                    break;
                default:
                    break;
            }


        }

        private delegate void UpdateProgressBarDelegate(System.Windows.DependencyProperty dp, Object value);
        public void MyLoginManager_OnLoginSpeedOfProgress(int parValue)
        {
            UpdateProgressBarDelegate updatePbDelegate = new UpdateProgressBarDelegate(progressBar.SetValue);
            Dispatcher.Invoke(updatePbDelegate, System.Windows.Threading.DispatcherPriority.Background, new object[] { System.Windows.Controls.ProgressBar.ValueProperty, Convert.ToDouble(parValue + 1) });
        }



        public void UpdateMessage(string msg, bool IsDelay = false)
        {
            if (msg != null)
            {
                this.Dispatcher.BeginInvoke((Action)delegate { labMessage.Content = msg; });

                if (IsDelay)
                {
                    Thread.Sleep(1000);
                }

            }
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            bool IsAutoLogin = ConfigUtil.Instance.IsAutoLogin;
            string name = txtLoginName.Text;
            string pass = txtLoginPwd.Password;
            if (IsAutoLogin && (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass)))
            {
                name = "admin";
                pass = "123456";
            }
            if (string.IsNullOrEmpty(name))
            {
                UpdateMessage("用户名不能为空");
                return;
            }

            if (string.IsNullOrEmpty(pass))
            {
                UpdateMessage("密码不能为空");
                return;
            }
            //加密
            string pwdCode = PasswordEncryption.Instance.Encode(pass);
            MSysFramUser sysFramUser = SysHcgMain.Login(name, pwdCode);
            if (sysFramUser != null)
            {
                string message = "";
                if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out message))
                {
                    progressBar.Value = 100;

                    OwnerUser.Instance.CurrentLoginUser = sysFramUser;
                    OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
                    OwnerUser.Instance.UserLoginTempI = sysFramUser;
                    OwnerUser.Instance.UserLoginTempII = sysFramUser;
                    timer.Close();
                    this.DialogResult = true;
                    //this.DialogResultEx = true;

                }
                else
                {
                    UpdateMessage(message);
                }
            }
            else
            {
                UpdateMessage("用户名或密码错误!");
                txtLoginName.Focus();
            }
        }




        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            //关闭指纹,
            Fpengine.CloseDevice();
            timer.Stop();
            timer.Enabled = false;
            //经过协商，取消 关闭登录窗体
            this.DialogResult = false;
            Close();

            //Environment.Exit(0);
        }

        /// <summary>
        /// 拖拽窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //  base.DragMove();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.DialogResult = true;
        }

        //private void txtLoginName_PreviewTextInput(object sender, TextChangedEventArgs e)
        //{

        //    BindingListView<MSysFramUser> listuser = OwnerUser.Instance.SysListUser.FindAll(p => p.LoginName.ToLower().Contains(txtLoginName.Text.ToLower()));
        //    txtLoginName.ItemsSource = listuser;
        //    txtLoginName.SelectedValuePath = "UserID";
        //    txtLoginName.DisplayMemberPath = "LoginName";
        //    if (txtLoginName.Items.Count > 0)
        //        txtLoginName.IsDropDownOpen = true;

        //}


        void txtSearch_Loaded(object sender, RoutedEventArgs e)
        {
            _rootGrid = txtLoginName.Template.FindName("root", txtLoginName) as Grid;
            _popupSuggestion = txtLoginName.Template.FindName("PART_Popup", txtLoginName) as Popup;
            _listSuggestion = txtLoginName.Template.FindName("PART_ItemList", txtLoginName) as ListBox;
            _listSuggestion.DisplayMemberPath = "LoginName";
            _listSuggestion.MaxHeight = 150;
            txtLoginName.PreviewKeyDown += new KeyEventHandler(txtSearch_PreviewKeyDown);

            txtLoginName.LostFocus += new RoutedEventHandler(txtSearch_LostFocus);
            txtLoginName.GotFocus += txtLoginName_GotFocus;
            _listSuggestion.PreviewMouseDown += new MouseButtonEventHandler(_listSuggestion_PreviewMouseDown);
            _listSuggestion.KeyDown += new KeyEventHandler(_listSuggestion_KeyDown);

            _popupSuggestion.CustomPopupPlacementCallback += new CustomPopupPlacementCallback(Repositioning);

            bool prevState = false;
            this.Deactivated += (s1, e1) =>
            {
                prevState = _popupSuggestion.IsOpen;
                _popupSuggestion.IsOpen = false;
            };
            this.Activated += (s1, e1) => _popupSuggestion.IsOpen = prevState;

            _interval.AutoReset = true;

            _interval.Elapsed += (s1, e1) =>
            {
                _interval.Stop();
                _isKeyEvent = false;

                string input = string.Empty;
                txtLoginName.Dispatcher.Invoke(new Action(() => input = txtLoginName.Text));
                if (input != string.Empty)
                {
                    var lst = OwnerUser.Instance.SysListUser.FindAll(p => p.LoginName.ToLower().Contains(input.ToLower()));

                    //if (lst.Count > 4)
                    //{
                    //    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.Height = 150));
                    //}
                    //else
                    //{
                    //    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.MaxHeight = 150));
                    //}

                    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.ItemsSource = lst));
                    _popupSuggestion.Dispatcher.Invoke(new Action(() => _popupSuggestion.IsOpen = lst.Count > 0));

                }
            };
        }

        void txtLoginName_GotFocus(object sender, RoutedEventArgs e)
        {
            KeyBoardHelper.HideInputPanel();
        }



        private Popup _popupSuggestion;
        private ListBox _listSuggestion;
        private Grid _rootGrid;
        System.Timers.Timer _interval = new System.Timers.Timer(300);
        bool _isKeyEvent = false;

        private CustomPopupPlacement[] Repositioning(Size popupSize, Size targetSize, Point offset)
        {
            return new CustomPopupPlacement[] {
                new CustomPopupPlacement(new Point((0.01 - offset.X), (_rootGrid.ActualHeight - offset.Y)), PopupPrimaryAxis.None) };
        }

        void _listSuggestion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.OriginalSource is ListBoxItem)
            {
                ListBoxItem tb = e.OriginalSource as ListBoxItem;

                e.Handled = true;
                switch (e.Key)
                {
                    case Key.Enter:
                        txtLoginName.Text = (tb.Content as string);
                        UpdateSource();
                        break;
                    default: e.Handled = false;
                        break;
                }
                if (e.Handled)
                {
                    Keyboard.Focus(txtLoginName);
                    _popupSuggestion.IsOpen = false;
                    txtLoginName.Select(txtLoginName.Text.Length, 0);
                }
            }
        }

        void _listSuggestion_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                TextBlock tb = e.OriginalSource as TextBlock;
                if (tb != null)
                {
                    txtLoginName.Text = tb.Text;
                    txtLoginName.SelectionStart = txtLoginName.Text.Length;
                    UpdateSource();
                    _popupSuggestion.IsOpen = false;
                    e.Handled = true;
                    //启动指纹
                    txtLoginPwd.Focus();
                }
            }
        }

        void UpdateSource()
        {
            if (this.GetBindingExpression(TextBox.TextProperty) != null)
                this.GetBindingExpression(TextBox.TextProperty).UpdateSource();
        }


        void txtSearch_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            _isKeyEvent = true;

            if (_listSuggestion.Items.Count > 0 && !(e.OriginalSource is ListBoxItem))
                switch (e.Key)
                {
                    case Key.Up:
                    case Key.Down:
                    case Key.Prior:
                    case Key.Next:
                        _listSuggestion.Focus();
                        _listSuggestion.SelectedIndex = 0;
                        ListBoxItem lbi = _listSuggestion.ItemContainerGenerator.ContainerFromIndex(
                            _listSuggestion.SelectedIndex) as ListBoxItem;
                        lbi.Focus();
                        _isKeyEvent = false;
                        e.Handled = true;
                        break;

                }
        }

        void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            _isKeyEvent = false;
            _interval.Close();


        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            var link = e.Source as Hyperlink;
            if (link.NavigateUri == null) return;

            System.Diagnostics.Process.Start(link.NavigateUri.AbsoluteUri);
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isKeyEvent)
            {
                _interval.Stop();
                _interval.Start();
            }
        }
        public bool? DialogResultEx
        {
            get;
            set;
        }
    }
}

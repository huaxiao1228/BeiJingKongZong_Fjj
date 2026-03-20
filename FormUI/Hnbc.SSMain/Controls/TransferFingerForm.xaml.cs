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
using System.Windows.Controls.Primitives;
using VirtualKeyboard.Letter;

namespace Hnbc.SSMain
{
    /// <summary>
    /// 见证人窗体验证
    /// </summary>
    public partial class TransferFingerForm : Window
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

        /// <summary>
        /// 见证人
        /// </summary>
        public MSysFramUser TransferUser { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public TransferFingerForm()
        {
            InitializeComponent();

            this.Loaded += RegisterForm_Loaded;
            refstr = new Byte[512];
            matstr = new Byte[512];
            timer = new System.Timers.Timer(300);
            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
            timer.Enabled = true;
            //启动定时器
            timer.Start();
        }

        void RegisterForm_Loaded(object sender, RoutedEventArgs e)
        {
            //OpenDevice();
            // 先打开设备
            Thread t = new Thread(OpenDevice);
            t.IsBackground = true;
            t.Start();
        }

        public void OpenDevice()
        {
            Fpengine.CloseDevice();
            if (Fpengine.OpenDevice(0, 0, 0) == 1)
            {
                if (Fpengine.LinkDevice() == 1)
                {
                    UpdateMessage("设备打开成功");
                    Fpengine.SetTimeOut(30);
                    Fpengine.GenFpChar();
                    if (Msg == null)
                    {
                        UpdateMessage("请输入接班人指纹", true);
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
                    Msg = "设备未打开";
                    UpdateMessage(Msg);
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
                        UpdateMessage(Msg, true);
                        Index--;
                    }
                    else
                    {
                        UpdateMessage(Msg);
                    }
                    break;
                case Fpengine.FPM_LIFT:
                    Msg = "请抬起手指";
                    UpdateMessage(Msg);
                    break;
                case Fpengine.FPM_TIMEOUT:
                    Msg = "等待超时";
                    UpdateMessage(Msg);
                    timer.Enabled = false;
                    break;
                case Fpengine.FPM_CAPTURE:
                    //采集图像
                    break;
                case Fpengine.FPM_ENROLL:
                    {
                        if (rm == 1)
                        {
                            Msg = "登记指纹模版成功";
                            UpdateMessage(Msg, true);
                        }
                        else
                        {
                            Msg = "登记指纹模版失败";
                            UpdateMessage(Msg, true);
                        }
                        timer.Enabled = false;
                    }
                    break;
                case Fpengine.FPM_GENCHAR:
                    if (rm == 1)
                    {

                        //Msg = "采集特征点成功";
                        //UpdateMessage(Msg);
                        Fpengine.GetFpStrByGen(ref matstr[0]);
                        MSysFramUser sysFramUser = SysHcgMain.ComparisonFpengin(matstr);
                        if (sysFramUser != null) //匹配成功
                        {
                            this.Dispatcher.BeginInvoke((Action)delegate
                            {

                                if (OwnerUser.Instance.CurrentLoginUser.UserID == sysFramUser.UserID)
                                {
                                    Msg = "接班人与当前登录人是同一个人,再次输入";
                                    UpdateMessage(Msg);
                                }
                                else
                                {
                                    TransferUser = sysFramUser;
                                    Msg = "指纹匹配接班人：" + sysFramUser.EmployeeName;
                                    UpdateMessage(Msg, false);
                                }
                                Fpengine.SetTimeOut(30);
                                Fpengine.GenFpChar();
                            });
                        }
                        else
                        {
                            Msg = "再次输入,或输入用户与密码";
                            UpdateMessage(Msg, true);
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
                    UpdateMessage(Msg);
                    break;
            }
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

        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            //关闭指纹,
            Fpengine.CloseDevice();
            timer.Stop();
            timer.Enabled = false;
            //经过协商，取消 关闭登录窗体
            DialogResult = false;
        }

        /// <summary>
        /// 拖拽窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            base.DragMove();
        }

        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (TransferUser!=null)
            {
                //关闭指纹,
                Fpengine.CloseDevice();
                timer.Stop();
                timer.Enabled = false;
                DialogResult = true;
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtLoginName.Text == "" || txtLoginName.Text == null)
            {
                UpdateMessage("用户名不能为空");
                return;
            }

            if (txtLoginPwd.Password == "" || txtLoginPwd.Password == null)
            {
                UpdateMessage("用户名不能为空");
                return;
            }

            //加密
            string pwdCode = PasswordEncryption.Instance.Encode(txtLoginPwd.Password);
            MSysFramUser sysFramUser = SysHcgMain.Login(txtLoginName.Text, pwdCode);
            if (sysFramUser != null)
            {
                if (OwnerUser.Instance.CurrentLoginUser.UserID == sysFramUser.UserID)
                {
                    UpdateMessage("接班人不能与当前登录人是同一个人");
                }
                else
                {
                    TransferUser = sysFramUser;
                    Msg = "用户名匹配接班人：" + sysFramUser.EmployeeName;
                    UpdateMessage(Msg, false);
                }
            }
            else
            {
                UpdateMessage("用户名或密码错误!");
                txtLoginName.Focus();
            }
        }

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
        

    }
}

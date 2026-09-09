using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
    public partial class NoticeWindow : Control
    {
        [Signal] public delegate void WindowClosedEventHandler();
        [Signal] public delegate void ConfirmButtonPressedEventHandler();

        [Export] private Label TitleLabel;
        [Export] private VBoxContainer ContentContainer;
        [Export] private HBoxContainer ButtonContainer;

        /// <summary>
        /// 显示通知窗口。
        /// </summary>
        /// <param name="title">通知标题</param>
        /// <param name="message">通知内容</param>
        public void ShowNotice(string title, string message)
        {
            SetTitle(title);
            ClearMessages();
            AddMessage(message);
            Visible = true;
        }

        /// <summary>
        /// 显示多条消息的通知窗口。
        /// </summary>
        /// <param name="title">通知标题</param>
        /// <param name="messages">通知内容数组</param>
        public void ShowNotice(string title, string[] messages)
        {
            SetTitle(title);
            ClearMessages();
            foreach (string message in messages)
            {
                AddMessage(message);
            }
            Visible = true;
        }

        /// <summary>
        /// 设置通知窗口的标题。
        /// </summary>
        /// <param name="title">通知标题</param>
        public void SetTitle(string title)
        {
            TitleLabel.Text = title;
        }

        /// <summary>
        /// 添加一条消息到通知窗口的内容区域。
        /// </summary>
        /// <param name="message">消息内容</param>
        public void AddMessage(string message)
        {
            Label messageLabel = new()
            {
                Text = message,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            ContentContainer.AddChild(messageLabel);
        }

        /// <summary>
        /// 清空通知窗口的内容区域的所有消息。
        /// </summary>
        public void ClearMessages()
        {
            foreach (Node child in ContentContainer.GetChildren()) child.QueueFree();
        }

        /// <summary>
        /// 添加一个按钮到通知窗口的按钮区域。
        /// </summary>
        /// <param name="button"></param>
        public void AddButton(Button button)
        {
            ButtonContainer.AddChild(button);
            ButtonContainer.Show();
        }

        /// <summary>
        /// 清空通知窗口的按钮区域的所有按钮。
        /// </summary>
        public void ClearButtons()
        {
            foreach (Node child in ButtonContainer.GetChildren()) child.QueueFree();
            ButtonContainer.Hide();
        }

        /// <summary>
        /// 关闭通知窗口并发出 WindowClosed 信号。
        /// </summary>
        public void Close()
        {
            QueueFree();
            EmitSignal(SignalName.WindowClosed);
        }

        /// <summary>
        /// 处理确认按钮点击事件，发出 ConfirmButtonPressed 信号并关闭窗口。
        /// </summary>
        public void OnConfirmButtonPressed()
        {
            EmitSignal(SignalName.ConfirmButtonPressed);
            Close();
        }
    }
}
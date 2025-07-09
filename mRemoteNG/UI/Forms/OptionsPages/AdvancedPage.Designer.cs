

using mRemoteNG.UI.Controls;

namespace mRemoteNG.UI.Forms.OptionsPages
{
    public sealed partial class AdvancedPage : OptionsPage
    {
        //UserControl overrides dispose to clean up the component list.
        [System.Diagnostics.DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components != null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        //Required by the Windows Form Designer
        private System.ComponentModel.Container components = null;

        //NOTE: The following procedure is required by the Windows Form Designer
        //It can be modified using the Windows Form Designer.
        //Do not modify it using the code editor.
        [System.Diagnostics.DebuggerStepThrough()]
        private void InitializeComponent()
        {
            chkAutomaticReconnect = new MrngCheckBox();
            lblSeconds = new MrngLabel();
            chkLoadBalanceInfoUseUtf8 = new MrngCheckBox();
            chkNoReconnect = new MrngCheckBox();
            SuspendLayout();
            // 
            // chkAutomaticReconnect
            // 
            chkAutomaticReconnect._mice = MrngCheckBox.MouseState.OUT;
            chkAutomaticReconnect.AutoSize = true;
            chkAutomaticReconnect.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkAutomaticReconnect.Location = new System.Drawing.Point(9, 8);
            chkAutomaticReconnect.Name = "chkAutomaticReconnect";
            chkAutomaticReconnect.Size = new System.Drawing.Size(421, 17);
            chkAutomaticReconnect.TabIndex = 1;
            chkAutomaticReconnect.Text = "Display reconnection dialog when disconnected from server (RDP && ICA only)";
            chkAutomaticReconnect.UseVisualStyleBackColor = true;
            chkAutomaticReconnect.CheckedChanged += chkAutomaticReconnect_CheckedChanged;
            // 
            // lblSeconds
            // 
            lblSeconds.AutoSize = true;
            lblSeconds.Location = new System.Drawing.Point(445, 178);
            lblSeconds.Name = "lblSeconds";
            lblSeconds.Size = new System.Drawing.Size(49, 13);
            lblSeconds.TabIndex = 9;
            lblSeconds.Text = "seconds";
            // 
            // chkLoadBalanceInfoUseUtf8
            // 
            chkLoadBalanceInfoUseUtf8._mice = MrngCheckBox.MouseState.OUT;
            chkLoadBalanceInfoUseUtf8.AutoSize = true;
            chkLoadBalanceInfoUseUtf8.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkLoadBalanceInfoUseUtf8.Location = new System.Drawing.Point(9, 54);
            chkLoadBalanceInfoUseUtf8.Name = "chkLoadBalanceInfoUseUtf8";
            chkLoadBalanceInfoUseUtf8.Size = new System.Drawing.Size(317, 17);
            chkLoadBalanceInfoUseUtf8.TabIndex = 2;
            chkLoadBalanceInfoUseUtf8.Text = "Use UTF8 encoding for RDP \"Load Balance Info\" property";
            chkLoadBalanceInfoUseUtf8.UseVisualStyleBackColor = true;
            // 
            // chkNoReconnect
            // 
            chkNoReconnect._mice = MrngCheckBox.MouseState.OUT;
            chkNoReconnect.AutoSize = true;
            chkNoReconnect.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkNoReconnect.Location = new System.Drawing.Point(27, 31);
            chkNoReconnect.Name = "chkNoReconnect";
            chkNoReconnect.Size = new System.Drawing.Size(430, 17);
            chkNoReconnect.TabIndex = 11;
            chkNoReconnect.Text = "Automatically try to reconnect when disconnected from server (RDP && ICA only)";
            chkNoReconnect.UseVisualStyleBackColor = true;
            chkNoReconnect.CheckedChanged += chkNoReconnect_CheckedChanged;
            // 
            // AdvancedPage
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(chkNoReconnect);
            Controls.Add(chkLoadBalanceInfoUseUtf8);
            Controls.Add(chkAutomaticReconnect);
            Controls.Add(lblSeconds);
            Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            Name = "AdvancedPage";
            Size = new System.Drawing.Size(610, 490);
            ResumeLayout(false);
            PerformLayout();
        }

        internal MrngCheckBox chkAutomaticReconnect;
        internal Controls.MrngLabel lblSeconds;
        private MrngCheckBox chkLoadBalanceInfoUseUtf8;
        internal MrngCheckBox chkNoReconnect;
    }
}

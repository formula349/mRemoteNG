using mRemoteNG.UI.Controls;
using mRemoteNG.Resources.Language;

namespace mRemoteNG.UI.Forms
{
	public 
	partial class FrmConnect : System.Windows.Forms.Form
	{
			
		//Form overrides dispose to clean up the component list.
		[System.Diagnostics.DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
                    if(components != null)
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
            lblUsername = new MrngLabel();
            lblPassword = new MrngLabel();
            btnOK = new MrngButton();
            btnCancel = new MrngButton();
            txtPort = new MrngTextBox();
            txtPassword = new MrngTextBox();
            lblHostname = new MrngLabel();
            txtUsername = new MrngTextBox();
            txtHostname = new MrngTextBox();
            lblPort = new MrngLabel();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(12, 58);
            lblUsername.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(110, 13);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "DOMAIN\\Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(12, 107);
            lblPassword.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(59, 13);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // btnOK
            // 
            btnOK._mice = MrngButton.MouseState.OUT;
            btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            btnOK.Location = new System.Drawing.Point(217, 218);
            btnOK.Name = "btnOK";
            btnOK.Size = new System.Drawing.Size(75, 23);
            btnOK.TabIndex = 7;
            btnOK.Text = Language._Ok;
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += BtnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel._mice = MrngButton.MouseState.OUT;
            btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Location = new System.Drawing.Point(298, 218);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(75, 23);
            btnCancel.TabIndex = 6;
            btnCancel.Text = Language._Cancel;
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // txtPort
            // 
            txtPort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtPort.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtPort.Location = new System.Drawing.Point(271, 25);
            txtPort.MaxLength = 5;
            txtPort.Name = "txtPort";
            txtPort.Size = new System.Drawing.Size(102, 22);
            txtPort.TabIndex = 4;
            txtPort.TextChanged += TxtPort_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtPassword.Location = new System.Drawing.Point(12, 123);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(361, 22);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += TxtPort_TextChanged;
            // 
            // lblHostname
            // 
            lblHostname.Location = new System.Drawing.Point(12, 9);
            lblHostname.Name = "lblHostname";
            lblHostname.Size = new System.Drawing.Size(59, 13);
            lblHostname.TabIndex = 8;
            lblHostname.Text = "Hostname:";
            // 
            // txtUsername
            // 
            txtUsername.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtUsername.Location = new System.Drawing.Point(12, 74);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(361, 22);
            txtUsername.TabIndex = 9;
            // 
            // txtHostname
            // 
            txtHostname.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtHostname.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtHostname.Location = new System.Drawing.Point(12, 25);
            txtHostname.Name = "txtHostname";
            txtHostname.Size = new System.Drawing.Size(253, 22);
            txtHostname.TabIndex = 10;
            // 
            // lblPort
            // 
            lblPort.Location = new System.Drawing.Point(271, 9);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(59, 13);
            lblPort.TabIndex = 11;
            lblPort.Text = "Port:";
            // 
            // FrmConnect
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(381, 249);
            ControlBox = false;
            Controls.Add(lblPort);
            Controls.Add(txtHostname);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblHostname);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtPort);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConnect";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "RDP Connection";
            FormClosed += ConnectForm_FormClosed;
            Load += FrmConnect_Load;
            ResumeLayout(false);
            PerformLayout();

        }
        private MrngTextBox txtHostname;
		private MrngTextBox txtPort;
        private MrngTextBox txtUsername;
        private MrngTextBox txtPassword;
        private MrngLabel lblHostname;
        private MrngLabel lblPort;
        private MrngLabel lblUsername;
		private MrngLabel lblPassword;
		private MrngButton btnOK;
		private MrngButton btnCancel;
    }
}

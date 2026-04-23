//using static System.Net.Mime.MediaTypeNames;

namespace GameForm
{
    partial class Result
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Result));
            lblREsultMessage = new Label();
            btnReturnToMenu = new Button();
            SuspendLayout();
            // 
            // lblREsultMessage
            // 
            lblREsultMessage.BackColor = Color.Transparent;
            lblREsultMessage.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblREsultMessage.ForeColor = Color.Black;
            lblREsultMessage.Location = new Point(50, 40);
            lblREsultMessage.Name = "lblREsultMessage";
            lblREsultMessage.Size = new Size(300, 60);
            lblREsultMessage.TabIndex = 0;
            lblREsultMessage.Text = "Результат игры:";
            lblREsultMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnReturnToMenu
            // 
            btnReturnToMenu.BackColor = Color.Red;
            btnReturnToMenu.FlatStyle = FlatStyle.Flat;
            btnReturnToMenu.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnReturnToMenu.Location = new Point(90, 180);
            btnReturnToMenu.Name = "btnReturnToMenu";
            btnReturnToMenu.Size = new Size(220, 40);
            btnReturnToMenu.TabIndex = 1;
            btnReturnToMenu.Text = "Выйти в меню";
            btnReturnToMenu.UseVisualStyleBackColor = false;
            // 
            // Result
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(382, 253);
            Controls.Add(btnReturnToMenu);
            Controls.Add(lblREsultMessage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Result";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Результат";
            ResumeLayout(false);
        }

        #endregion

        private Label lblREsultMessage;
        private Button btnReturnToMenu;
    }
}

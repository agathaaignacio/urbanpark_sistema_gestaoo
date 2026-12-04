namespace FrmUrbanPark
{
    partial class frmListVagas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListVagas));
            flwCardVagas = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flwCardVagas
            // 
            flwCardVagas.Dock = DockStyle.Bottom;
            flwCardVagas.Location = new Point(0, 108);
            flwCardVagas.Margin = new Padding(5);
            flwCardVagas.Name = "flwCardVagas";
            flwCardVagas.Padding = new Padding(15);
            flwCardVagas.Size = new Size(905, 479);
            flwCardVagas.TabIndex = 0;
            flwCardVagas.Paint += flwCardVagas_Paint;
            // 
            // frmListVagas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 587);
            Controls.Add(flwCardVagas);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmListVagas";
            Text = "List Vagas";
            Load += frmListVagas_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flwCardVagas;
    }
}
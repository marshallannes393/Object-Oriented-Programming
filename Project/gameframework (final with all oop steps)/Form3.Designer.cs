namespace gameforproject
{
    partial class Form3
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.GameLoopTimer = new System.Windows.Forms.Timer(this.components);
        this.SuspendLayout();
        // 
        // GameLoopTimer
        // 
        this.GameLoopTimer.Enabled = false;
        this.GameLoopTimer.Interval = 50;
        this.GameLoopTimer.Tick += new System.EventHandler(this.GameLoopTimer_Tick);
        // 
        // Form3
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.Black;
        this.BackgroundImage = Properties.Resources.Background_2_Stars;
        this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.ClientSize = new System.Drawing.Size(800, 600);
        this.DoubleBuffered = true;
        this.Name = "Form3";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Gravity Framework Test";
        this.Load += new System.EventHandler(this.Form3_Load);
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Timer GameLoopTimer;
}
}

using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class TextEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private TextBox txtValue = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 18);
        lblTitle.Text = "Название элемента";
        txtValue = new TextBox();
        txtValue.Location = new Point(210, 18);
        txtValue.Size = new Size(240, 27);
        btnSave = new Button();
        btnSave.Location = new Point(24, 390);
        btnSave.Size = new Size(190, 32);
        btnSave.Text = "Сохранить";
        btnCancel = new Button();
        btnCancel.Location = new Point(234, 390);
        btnCancel.Size = new Size(190, 32);
        btnCancel.Text = "Отмена";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TextEditForm";
        Controls.Add(lblTitle);
        Controls.Add(txtValue);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
    }
}

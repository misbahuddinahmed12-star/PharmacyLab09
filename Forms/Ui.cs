using System.Drawing;
using System.Windows.Forms;

namespace Pharmacy.Forms
{
    /// <summary>Shared colours and small design helpers for every form.</summary>
    public static class Ui
    {
        public static readonly Color Navy = Color.FromArgb(18, 57, 91);
        public static readonly Color Customer = Color.FromArgb(46, 90, 136);   // blue
        public static readonly Color Owner = Color.FromArgb(46, 125, 50);      // green
        public static readonly Color Admin = Color.FromArgb(106, 76, 147);     // purple
        public static readonly Color Danger = Color.FromArgb(183, 28, 28);     // red

        public static void Setup(Form form, string title, int width, int height, Color headerColor)
        {
            form.Text = title;
            form.ClientSize = new Size(width, height);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Font = new Font("Segoe UI", 10F);
            form.BackColor = Color.White;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;

            Label header = new Label
            {
                Text = title,
                Location = new Point(0, 0),
                Size = new Size(width, 48),
                BackColor = headerColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            form.Controls.Add(header);
        }

        public static Label AddLabel(Form form, string text, int x, int y,
                                     int width = 300, bool bold = false)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                MaximumSize = new Size(width, 0),
                Font = new Font("Segoe UI", 10F,
                                bold ? FontStyle.Bold : FontStyle.Regular)
            };
            form.Controls.Add(label);
            return label;
        }

        public static TextBox AddTextBox(Form form, int x, int y, int width = 320)
        {
            TextBox box = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28)
            };
            form.Controls.Add(box);
            return box;
        }

        public static ComboBox AddCombo(Form form, int x, int y, int width = 320)
        {
            ComboBox combo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            form.Controls.Add(combo);
            return combo;
        }

        public static Button AddButton(Form form, string text, int x, int y,
                                       int width = 160, bool primary = true)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 38),
                BackColor = primary ? Ui.Owner : Color.White,
                ForeColor = primary ? Color.White : Ui.Navy,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = primary ? Ui.Owner : Ui.Navy;
            form.Controls.Add(button);
            return button;
        }

        public static Label AddNote(Form form, string text, int x, int y,
                                    int width, int height = 52)
        {
            Label note = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.FromArgb(255, 248, 225),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8)
            };
            form.Controls.Add(note);
            return note;
        }
    }
}

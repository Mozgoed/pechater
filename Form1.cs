using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Reflection;

namespace pechater
{
    public partial class Form1 : Form
    {
        // Leave time for the receiving application to process each injected character.
        private const int MIN_KEY_INTERVAL_MS = 50;

        private readonly CheckBox chbAutoLayout = new CheckBox
        {
            Name = "chbAutoLayout",
            Text = "Автосмена раскладки",
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        private readonly ComboBox cmbLayoutShortcut = new ComboBox
        {
            Name = "cmbLayoutShortcut",
            AccessibleName = "Сочетание клавиш для смены раскладки",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        public Form1()
        {
            btnToBtoa = new Button();
            btnFromBtoa = new Button();
            InitializeComponent();

            // Keep the conversion rows in place while adding room below them.
            int bottomMargin = btnToBtoa.Top - btnToBase64.Bottom + txtText.Top;
            int extraHeight = Math.Max(btnToBtoa.Bottom, btnFromBtoa.Bottom) + bottomMargin - ClientSize.Height;
            if (extraHeight > 0)
            {
                int formHeight = Height + extraHeight;
                Height = formHeight;
                btnStart.Height -= extraHeight;
                btnToBase64.Top -= extraHeight;
                btnFromBase64.Top -= extraHeight;
                btnToBtoa.Top -= extraHeight;
                btnFromBtoa.Top -= extraHeight;
                MinimumSize = new Size(MinimumSize.Width, formHeight);
            }

            chbAutoLayout.TabIndex = chbOnTop.TabIndex + 1;
            Controls.Add(chbAutoLayout);
            // Resolve AutoSize before positioning the right-anchored checkbox.
            chbAutoLayout.Size = chbAutoLayout.PreferredSize;
            chbAutoLayout.Location = new Point(chbOnTop.Left, btnStart.Top);
            int gap = btnStart.Top - chbOnTop.Bottom;
            cmbLayoutShortcut.TabIndex = chbAutoLayout.TabIndex + 1;
            cmbLayoutShortcut.Items.AddRange(new object[]
            {
                LayoutShortcut.WinSpace, LayoutShortcut.CtrlShift, LayoutShortcut.AltShift
            });
            cmbLayoutShortcut.SelectedItem = LayoutShortcut.CtrlShift;
            Controls.Add(cmbLayoutShortcut);
            cmbLayoutShortcut.Width = btnStart.Width;
            cmbLayoutShortcut.Location = new Point(btnStart.Left, chbAutoLayout.Bottom + gap);
            int rowHeight = cmbLayoutShortcut.Bottom + gap - btnStart.Top;
            Height += rowHeight;
            MinimumSize = new Size(MinimumSize.Width, Height);
            btnStart.SetBounds(btnStart.Left, btnStart.Top + rowHeight,
                btnStart.Width, btnStart.Height - rowHeight);

            var asm = Assembly.GetEntryAssembly();
            if (asm != null)
            {
                Text += " " + asm.GetName().Version.ToString();
            }
        }
        BackgroundWorker worker;
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (btnStart.Text == "Старт")
            {
                foreach (Control control in Controls)
                    control.Enabled = false;
                btnStart.Enabled = true;
                btnStart.Text = "Стоп";

                worker = new BackgroundWorker();
                bool autoLayout = chbAutoLayout.Checked;
                var shortcut = (LayoutShortcut)cmbLayoutShortcut.SelectedItem;
                string text = txtText.Text.Replace("\r\n", "\n").Replace('\r', '\n');
                int startDelay = Math.Max(0, (int)numTimeDelay.Value) * 1000;
                int delay = radTypeDelay.Checked ? Math.Max(0, (int)numTypeDelay.Value)
                    : numSpeed.Value == 0 ? 0 : (int)(60000 / numSpeed.Value);
                int slowCount = !autoLayout && !radTypeDelay.Checked && numSpeed.Value == 0
                    ? 0 : (int)numSlowLettersCount.Value;
                int slowDelay = (int)numSlowDelay.Value;
                worker.DoWork += (source, args) =>
                {
                    System.Threading.Thread.Sleep(startDelay);
                    // SendKeys interprets punctuation in user text as keyboard commands.
                    var keyboard = new LayoutKeyboard(shortcut);
                    for (int i = 0; i < text.Length; i++)
                    {
                        System.Threading.Thread.Sleep(Math.Max(delay, MIN_KEY_INTERVAL_MS));
                        if (worker.CancellationPending)
                            break;
                        char character = text[i];
                        if (autoLayout)
                        {
                            keyboard.SelectLayout(character);
                            if (worker.CancellationPending)
                                break;
                        }
                        keyboard.TypeCharacter(character);
                        if (i < slowCount)
                            System.Threading.Thread.Sleep(slowDelay);
                    }
                    args.Cancel = worker.CancellationPending;
                };
                worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
                worker.WorkerSupportsCancellation = true;
                worker.RunWorkerAsync();
            }
            else
            {
                if (worker.IsBusy)
                    worker.CancelAsync();
            }
        }

        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            foreach (Control control in Controls)
                control.Enabled = true;
            btnStart.Text = "Старт";
            if (e.Error != null)
                MessageBox.Show(this, e.Error.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnCleanHTML_Click(object sender, EventArgs e)
        {
            txtText.Text = Regex.Replace(txtText.Text, "<[^>]+>", string.Empty);
        }

        private void btnClearText_Click(object sender, EventArgs e)
        {
            txtText.Clear();
        }

        private void numTimeDelay_ValueChanged(object sender, EventArgs e)
        {
            if (numTimeDelay.Value < 0)
                lblTimeDelay.ForeColor = Color.Silver;
            else
                lblTimeDelay.ForeColor = Color.Black;
        }

        private void numSpeed_ValueChanged(object sender, EventArgs e)
        {
            if (numSpeed.Value == 0)
                lblSpeed.ForeColor = Color.Silver;
            else
                lblSpeed.ForeColor = Color.Black;
        }

        private void numTypeDelay_ValueChanged(object sender, EventArgs e)
        {
            if (numTypeDelay.Value < 0)
                lblTypeDelay.ForeColor = Color.Silver;
            else
                lblTypeDelay.ForeColor = Color.Black;
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (numTimeDelay.Value >= 0)
                System.Threading.Thread.Sleep((int)numTimeDelay.Value * 1000);

            for (byte b = 0; b < 255; b++)
                SendKeys.SendWait("{BS}");
        }

        private void chbOnTop_CheckedChanged(object sender, EventArgs e)
        {
            TopMost = chbOnTop.Checked;
        }

        private void btnRu2En_Click(object sender, EventArgs e)
        {
            string result = string.Empty;
            keys k = new keys(Lang.ru);
            foreach (char c in txtText.Text)
            {
                result += k.getChar(c, Lang.en);
            }
            txtText.Text = result;
        }

        private void btnToBase64_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(txtText.Text);
                txtText.Text = Convert.ToBase64String(bytes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка кодирования: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFromBase64_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(txtText.Text);
                txtText.Text = Encoding.UTF8.GetString(bytes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка декодирования: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToBtoa_Click(object sender, EventArgs e)
        {
            try
            {
                // JavaScript btoa: each char as Latin1 byte (ISO-8859-1)
                byte[] bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(txtText.Text);
                txtText.Text = Convert.ToBase64String(bytes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка btoa: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFromBtoa_Click(object sender, EventArgs e)
        {
            try
            {
                // JavaScript atob: base64 -> Latin1 string
                byte[] bytes = Convert.FromBase64String(txtText.Text);
                txtText.Text = Encoding.GetEncoding("ISO-8859-1").GetString(bytes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка atob: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void numSlowLettersCount_ValueChanged(object sender, EventArgs e)
        {
            if (numSlowLettersCount.Value == 0)
            {
                lblSlowDelay.ForeColor = Color.Silver;
                lblSlowLettersCount.ForeColor = Color.Silver;
                numSlowDelay.Enabled = false;
            }
            else
            {
                lblSlowDelay.ForeColor = Color.Black;
                lblSlowLettersCount.ForeColor = Color.Black;
                numSlowDelay.Enabled = true;
            }
        }
    }

    public struct keys
    {
        char[,] key;
        Lang from;
        public keys(Lang from)
        {
            this.from = from;
            key = new char[2, 73];
            key[0, 0] = '`'; key[1, 0] = 'ё';
            key[0, 1] = '~'; key[1, 1] = 'Ё';
            key[0, 2] = 'q'; key[1, 2] = 'й';
            key[0, 3] = 'Q'; key[1, 3] = 'Й';
            key[0, 4] = 'w'; key[1, 4] = 'ц';
            key[0, 5] = 'W'; key[1, 5] = 'Ц';
            key[0, 6] = 'e'; key[1, 6] = 'у';
            key[0, 7] = 'E'; key[1, 7] = 'У';
            key[0, 8] = 'r'; key[1, 8] = 'к';
            key[0, 9] = 'R'; key[1, 9] = 'К';
            key[0, 10] = 't'; key[1, 10] = 'е';
            key[0, 11] = 'T'; key[1, 11] = 'Е';
            key[0, 12] = 'y'; key[1, 12] = 'н';
            key[0, 13] = 'Y'; key[1, 13] = 'Н';
            key[0, 14] = 'u'; key[1, 14] = 'г';
            key[0, 15] = 'U'; key[1, 15] = 'Г';
            key[0, 16] = 'i'; key[1, 16] = 'ш';
            key[0, 17] = 'I'; key[1, 17] = 'Ш';
            key[0, 18] = 'o'; key[1, 18] = 'щ';
            key[0, 19] = 'O'; key[1, 19] = 'Щ';
            key[0, 20] = 'p'; key[1, 20] = 'з';
            key[0, 21] = 'P'; key[1, 21] = 'З';
            key[0, 22] = '['; key[1, 22] = 'х';
            key[0, 23] = '{'; key[1, 23] = 'Х';
            key[0, 24] = ']'; key[1, 24] = 'ъ';
            key[0, 25] = '}'; key[1, 25] = 'Ъ';
            key[0, 26] = 'a'; key[1, 26] = 'ф';
            key[0, 27] = 'A'; key[1, 27] = 'Ф';
            key[0, 28] = 's'; key[1, 28] = 'ы';
            key[0, 29] = 'S'; key[1, 29] = 'Ы';
            key[0, 30] = 'd'; key[1, 30] = 'в';
            key[0, 31] = 'D'; key[1, 31] = 'В';
            key[0, 32] = 'f'; key[1, 32] = 'а';
            key[0, 33] = 'F'; key[1, 33] = 'А';
            key[0, 34] = 'g'; key[1, 34] = 'п';
            key[0, 35] = 'G'; key[1, 35] = 'П';
            key[0, 36] = 'h'; key[1, 36] = 'р';
            key[0, 37] = 'H'; key[1, 37] = 'Р';
            key[0, 38] = 'j'; key[1, 38] = 'о';
            key[0, 39] = 'J'; key[1, 39] = 'О';
            key[0, 40] = 'k'; key[1, 40] = 'л';
            key[0, 41] = 'K'; key[1, 41] = 'Л';
            key[0, 42] = 'l'; key[1, 42] = 'д';
            key[0, 43] = 'L'; key[1, 43] = 'Д';
            key[0, 44] = ';'; key[1, 44] = 'ж';
            key[0, 45] = ':'; key[1, 45] = 'Ж';
            key[0, 46] = '\''; key[1, 46] = 'э';
            key[0, 47] = '"'; key[1, 47] = 'Э';
            key[0, 48] = 'z'; key[1, 48] = 'я';
            key[0, 49] = 'Z'; key[1, 49] = 'Я';
            key[0, 50] = 'x'; key[1, 50] = 'ч';
            key[0, 51] = 'X'; key[1, 51] = 'Ч';
            key[0, 52] = 'c'; key[1, 52] = 'с';
            key[0, 53] = 'C'; key[1, 53] = 'С';
            key[0, 54] = 'v'; key[1, 54] = 'м';
            key[0, 55] = 'V'; key[1, 55] = 'М';
            key[0, 56] = 'b'; key[1, 56] = 'и';
            key[0, 57] = 'B'; key[1, 57] = 'И';
            key[0, 58] = 'n'; key[1, 58] = 'т';
            key[0, 59] = 'N'; key[1, 59] = 'Т';
            key[0, 60] = 'm'; key[1, 60] = 'ь';
            key[0, 61] = 'M'; key[1, 61] = 'Ь';
            key[0, 62] = ','; key[1, 62] = 'б';
            key[0, 63] = '<'; key[1, 63] = 'Б';
            key[0, 64] = '.'; key[1, 64] = 'ю';
            key[0, 65] = '>'; key[1, 65] = 'Ю';
            key[0, 66] = '/'; key[1, 66] = '.';
            key[0, 67] = '?'; key[1, 67] = ',';

            key[0, 68] = '@'; key[1, 68] = '"';
            key[0, 69] = '#'; key[1, 69] = '№';
            key[0, 70] = '$'; key[1, 70] = ';';
            key[0, 71] = '^'; key[1, 71] = ':';
            key[0, 72] = '&'; key[1, 72] = '?';
        }
        public char getChar(char letter, Lang to)
        {
            for (byte b = 0; b < key.GetLength(1); b++)
            {
                if (letter == key[(byte)from, b])
                    return key[(byte)to, b];
            }
            return letter;
        }
    }
    public enum Lang : byte
    {
        en = 0,
        ru = 1
    }
}




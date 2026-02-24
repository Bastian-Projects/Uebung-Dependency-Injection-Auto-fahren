using System.Security.Policy;
using static System.Windows.Forms.AxHost;

namespace AutoAufgabeMitDI
{
    public partial class Mein_Auto : Form
    {
        Typ currentType = (Typ)5;
        Marke currentBrand = (Marke)9;
        private readonly IAuto _car;
        public Mein_Auto(IAuto car)
        {
            _car = car;
            InitializeComponent();
            typDropdown.DataSource = Enum.GetValues(typeof(Typ));
            typDropdown.SelectedIndex = -1;
            markeDropdown.DataSource = Enum.GetValues(typeof(Marke));
            markeDropdown.SelectedIndex = -1;
        }

        private void Info_Click(object sender, EventArgs e)
        {
            if (typDropdown.SelectedIndex != -1 && markeDropdown.SelectedIndex != -1)
            {
                ausgabeTextBox.Text += $"Das Fahrzeug der Marke '{currentBrand.ToString()}' ist ein/e {currentType.ToString()}\n";
            }
        }
        private void MotorStarten(object sender, EventArgs e)
        {
            if (typDropdown.SelectedIndex == -1 || markeDropdown.SelectedIndex == -1) { ausgabeTextBox.Text += "Es wurde kein Fahrzeug gefunden!\n"; return; }
            if (_car.startMotor())
            {
                ausgabeTextBox.Text += "Der Motor wurde gestartet.\n";
            }
            else if (!_car.startMotor())
            {
                ausgabeTextBox.Text += "Der Motor läuft bereits!\n";
            }
        }

        private void MotorStoppen(object sender, EventArgs e)
        {
            if (typDropdown.SelectedIndex == -1 || markeDropdown.SelectedIndex == -1) { ausgabeTextBox.Text += "Es wurde kein Fahrzeug gefunden!\n"; return; }
            if (!_car.stopMotor())
            {
                ausgabeTextBox.Text += "Der Motor wurde gestoppt.\n";
            }
            else if (_car.stopMotor())
            {
                ausgabeTextBox.Text += "Der Motor ist schon aus.\n";
            }
        }

        private void GeschwindigkeitErhoehen(object sender, EventArgs e)
        {
            string speed = _car.GeschwindigkeitErhoehen();
            if (_car.statusMotor())
            {
                ausgabeTextBox.Text += $"Die Geschwindigkeit beträgt {speed} km/h.\n";
            }
            else if (!_car.statusMotor()) ausgabeTextBox.Text += "Bitte Motor starten!\n";
        }

        private void GeschwindigkeitVerringern(object sender, EventArgs e)
        {
            string speed = _car.GeschwindigkeitVerringern();
            if (_car.statusMotor())
            {
                if (speed.Contains("Motor ausschalten")) ausgabeTextBox.Text += "Motor ausschalten\n";
                else ausgabeTextBox.Text += $"Die Geschwindigkeit beträgt {speed} km/h.\n";
            }
            else if (!_car.statusMotor()) ausgabeTextBox.Text += "Bremsen nicht notwendig!\n";
        }

        private void typeDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (typDropdown.SelectedIndex != -1)
            {
                currentType = (Typ)typDropdown.SelectedItem;
                _car.SetTyp(currentType);
            }
        }

        private void brandDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (markeDropdown.SelectedIndex != -1)
            {

                currentBrand = (Marke)markeDropdown.SelectedItem;
                _car.SetMarke(currentBrand);
            }
        }
    }
}

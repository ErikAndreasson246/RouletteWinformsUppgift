using Timer = System.Windows.Forms.Timer;

namespace RouletteWinformsUppgift
{
    public partial class Form1 : Form
    {
        //Detta är hur mycket pengar du har.
        int ekonomi = 100;

        //Denna håller koll på hur mycket pengar du totalt spenderat och ifall du hamnar på grön får du tillbaka allt
        int totalAmountSpent = 0;


        Timer spinWheel;


        //Alla bilder som får hjulet att snurra
        string[] frames =
            ["(01) RouletteHjul 0", "(02) RouletteHjul 26", "(03) RouletteHjul 3", "(04) RouletteHjul 35", "(05) RouletteHjul 12",
            "(06) RouletteHjul 28", "(07) RouletteHjul 7", "(08) RouletteHjul 29", "(09) RouletteHjul 18", "(10) RouletteHjul 22",
            "(11) RouletteHjul 9", "(12) RouletteHjul 31", "(13) RouletteHjul 14", "(14) RouletteHjul 20", "(15) RouletteHjul 1",
            "(16) RouletteHjul 33", "(17) RouletteHjul 16", "(18) RouletteHjul 24", "(19) RouletteHjul 5", "(20) RouletteHjul 10",
            "(21) RouletteHjul 23", "(22) RouletteHjul 8", "(23) RouletteHjul 30", "(24) RouletteHjul 11", "(25) RouletteHjul 36",
            "(26) RouletteHjul 13", "(27) RouletteHjul 27", "(28) RouletteHjul 6", "(29) RouletteHjul 34", "(30) RouletteHjul 17",
            "(31) RouletteHjul 25", "(32) RouletteHjul 2", "(33) RouletteHjul 21", "(34) RouletteHjul 4", "(35) RouletteHjul 19",
            "(36) RouletteHjul 15", "(37) RouletteHjul 32"];

        //Detta är alla nummer i ordning så att de synkas med vilken bild som visas på hjulet
        int[] rouletteNumber = [0, 26, 3, 35, 12, 28, 7, 29, 18,
            22, 9, 31, 14, 20, 1, 33, 16, 24, 5, 10, 23, 8, 30,
            11, 36, 13, 27, 6, 34, 17,25, 2, 21, 4, 19, 15, 32];

        //Det finns enklare sätt att göra detta på men jag tyckte det var simpelt att skriva vilken färg varje index har eftersom de då synkas
        //med varje vinstnummer
        string[] rouletteColors = ["green", "black", "red", "black", "red", "black", "red", "black", "red", "black", "red", "black",
            "red", "black", "red", "black", "red", "black", "red", "black", "red","black", "red", "black", "red", "black",
            "red", "black", "red", "black", "red", "black", "red", "black", "red", "black", "red",];

        //Dessa används för att hålla koll på vilken bild hjulet är på
        int currFrame = 0;
        int totalAmountOfFrames;

        //Dessa  används för att bestämma när hjulet ska stanna
        int winNumber;
        int wheelStopNumber;
        int intervalModifier = 1;

        //Dessa är vad du satsat på och hur mycket du satsar
        int chosenTal;
        int satsning;

        string chosenGamemode;
        string chosenColor;
        string chosenHögtLågt;
        string chosenJämntUdda;

        //Några bools som används för vissa checkar senare i koden
        bool wheelIsSpinning = false;
        bool nonNumberEntered;


        //I Form1 uppdaterar vi först hur mycket start pengar vi har beroende på vad Ekonomi variabeln är och sedan assignar vi en Timer
        //som ska användas för att snurra hjulet
        public Form1()
        {
            InitializeComponent();
            ekonomiText.Text = "Pengar: " + ekonomi.ToString() + "kr";
            spinWheel = new Timer();
            spinWheel.Interval = 1;
            spinWheel.Tick += new EventHandler(button1_Click);
        }

        //Button1_Click är den knappen som snurrar hjulet
        private void button1_Click(object sender, EventArgs e)
        {

            // Här har vi en check för att se ifall hjulet snurrar och ifall det inte gör det körs denna.
            //Jag har denna checken eftersom jag endast vill att SpinTheWheel ska loopas och resterande kod ska bara generara ett vinstnummer osv
            if (!wheelIsSpinning)
            {
                //Här sker lite start uträkningar som att ta bort det man satsat från sin ekonomi och sätta standard värdena på snurrhastigheten osv.
                currFrame = 0;
                ekonomi -= satsning;
                ekonomiText.Text = ekonomi.ToString() + "kr";
                spinWheel.Interval = 1;
                totalAmountOfFrames = 0;
                //skapar ett random nummer för vinst och lägger sedan till 100 på den för att få hjulet att
                //snurra längre plus en bättre effekt på hur hjulet saktar ner
                winNumber = new Random().Next(0, 37);

                //Här ger jag ett värde till en variabel som ska hantera hastigheten på hjulet
                wheelStopNumber = winNumber;
                intervalModifier = wheelStopNumber + 72; //Jag lägger till 72 för att få hjulet att snurra längre

                wheelIsSpinning = true;

                ToggleEnabled(false);
            }
            SpinTheWheel();


        }

        //Detta är funktionen som får hjulet att snurra
        void SpinTheWheel()
        {
            if (currFrame >= 36) currFrame = 0;
            currFrame++;
            Bitmap bmp = (Bitmap)Properties.Resources.ResourceManager.GetObject(frames[currFrame]);
            RouletteHjul.Image = bmp;
            spinWheel.Start();
            CalculateTimeUntilWin();

            if (totalAmountOfFrames >= intervalModifier)
            {
                spinWheel.Stop();
                wheelIsSpinning = false;

                HandleWin();
                ToggleEnabled(true);
            }
        }

        //Den här funktionen kalkylerar hur långt det är kvar tills hjulet ska stanna
        void CalculateTimeUntilWin()
        {
            totalAmountOfFrames++;
            int frameDiff = intervalModifier - totalAmountOfFrames;
            if (frameDiff <= 0) return; // Denna check för att jag aldrig ska kunna dela intervalModifier med ett värde som är = 0 eller mindre

            //Här sker själva hastighets uträkningen bereonde på hur långt det är kvar tills hjulet ska stanna
            spinWheel.Interval += intervalModifier / frameDiff;
        }
        

        //Denna funktion är skapad från satsaTextBoxen och i den har jag gjort så att man endast kan skriva siffror, inga bokstäver
        void satsaTextBox_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9)
                {
                    if (e.KeyCode != Keys.Back)
                    {
                        nonNumberEntered = true;
                    }
                }
            }
        }
        
        //Denna samarbetar med den övre funktionen
        private void satsaTextBox_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                e.Handled = true;
            }
        }

        //Dessa funktioner är endast till för att sköta menyn, dölja andra fönster och visa de fönstet du valt
        private void talButton_Click(object sender, EventArgs e)
        {
            chosenGamemode = "tal";
            TalPanel.Visible = true;
            RöttSvartPanel.Visible = false;
            HögtLågtPanel.Visible = false;
            JämntUddaPanel.Visible = false;

        }

        private void färgButton_Click(object sender, EventArgs e)
        {
            chosenGamemode = "färg";
            TalPanel.Visible = false;
            RöttSvartPanel.Visible = true;
            HögtLågtPanel.Visible = false;
            JämntUddaPanel.Visible = false;
        }

        private void högtLågtButton_Click(object sender, EventArgs e)
        {
            chosenGamemode = "högt/lågt";
            TalPanel.Visible = false;
            RöttSvartPanel.Visible = false;
            HögtLågtPanel.Visible = true;
            JämntUddaPanel.Visible = false;
        }

        private void jämntUddaButton_Click(object sender, EventArgs e)
        {
            chosenGamemode = "jämnt/udda";
            TalPanel.Visible = false;
            RöttSvartPanel.Visible = false;
            HögtLågtPanel.Visible = false;
            JämntUddaPanel.Visible = true;
        }


        //Dessa funktioner kommer ihåg vad du satsat på
        private void ChooseColor(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                chosenColor = (string)btn.Tag;
            }
        }

        private void ChooseHögtLågt(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                chosenHögtLågt = (string)btn.Tag;
            }
        }

        private void ChooseJämntUdda(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                chosenJämntUdda = (string)btn.Tag;
            }
        }

        private void LockInButton_Click(object sender, EventArgs e)
        {
            satsning = Convert.ToInt32(satsaTextBox.Text);
        }

        private void LockInTal_Click(object sender, EventArgs e)
        {
            chosenTal = Convert.ToInt32(talTextBox.Text);
        }

        //Denna funktion kollar vilket vinstsystem som ska användas beroende på vilket gamemode du valt
        void HandleWin()
        {
            if (chosenGamemode == "tal")
            {
                HandleTal();
            }
            else if (chosenGamemode == "färg")
            {
                HandleFärg();
            }
            else if (chosenGamemode == "högt/lågt")
            {
                HandleHögtLågt();
            }
            else if (chosenGamemode == "jämnt/udda")
            {
                HandleJämntUdda();
            }


        }


        //Dessa funktioner sköter vinsten för alla olika gamemodes, de kollar ifall du vunnit eller inte och sedan ger dig ditt pris ifall du vunnit
        //De skriver också ut hur mycket du vann och hur mycket din satsning ökat med
        void HandleTal()
        {
            if (chosenTal == 0 && winNumber == 0)
            {
                ekonomi += totalAmountSpent;
                ekonomiText.Text = ekonomi.ToString() + "kr";
                VinstSumma.Text = totalAmountSpent.ToString() + "kr";
                SatsningProcent.Text = "Du vann tillbaks allt du tidigare spenderat";
            }
            else if (chosenTal == rouletteNumber[winNumber])
            {
                ekonomi *= 36;
                ekonomiText.Text = ekonomi.ToString() + "kr";
                VinstSumma.Text = (satsning * 36).ToString() + "kr";
                SatsningProcent.Text = 36 + " x " + satsning;
            }
            else { Loss(); }
        }

        void HandleFärg()
        {
            if (chosenColor == "green" && rouletteColors[winNumber] == "green")
            {
                ekonomi += totalAmountSpent;
                ekonomiText.Text = ekonomi.ToString() + "kr";
                VinstSumma.Text = totalAmountSpent.ToString() + "kr";
                SatsningProcent.Text = "Du vann tillbaks allt du tidigare spenderat";
            }
            else if (chosenColor == rouletteColors[winNumber])
            {
                Win2x();
            }
            else { Loss(); }
        }

        void HandleHögtLågt()
        {
            if (chosenHögtLågt == "högt" && rouletteNumber[winNumber] >= 19)
            {
                Win2x();
            }
            else if (chosenHögtLågt == "lågt" && rouletteNumber[winNumber] <= 18)
            {
                Win2x();
            }
            else { Loss(); }
        }

        void HandleJämntUdda()
        {

            if (chosenJämntUdda == "jämnt" && rouletteNumber[winNumber] % 2 == 0)
            {
                Win2x();
            }
            else if (chosenJämntUdda == "udda" && rouletteNumber[winNumber] % 2 == 1)
            {
                Win2x();
            } 
            else { Loss(); }
        }

        //Denna funktion är till för om man vinner x 2 eftersom man gör det på 3 av mina gamemodes
        void Win2x()
        {
            ekonomi += satsning * 2;
            ekonomiText.Text = ekonomi.ToString() + "kr";
            VinstSumma.Text = (satsning * 2).ToString() + "kr";
            SatsningProcent.Text = 2 + " x " + satsning;
        }

        //Denna skriver ut all information du behöver ifall du förlorar
        void Loss()
        {
            VinstSumma.Text = 0 + "kr";
            SatsningProcent.Text = 0 + " x " + satsning;
        }

        //Denna funktion låser alla knappar så att du inte kan göra några ändringar undertiden hjulet snurrar
        void ToggleEnabled(bool isEnabled)
        {
            talTextBox.Enabled = isEnabled;
            talButton.Enabled = isEnabled;
            färgButton.Enabled = isEnabled;
            redButton.Enabled = isEnabled;
            blackButton.Enabled = isEnabled;
            greenButton.Enabled = isEnabled;
            högtLågtButton.Enabled = isEnabled;
            button2.Enabled = isEnabled;
            button3.Enabled = isEnabled;
            jämntUddaButton.Enabled = isEnabled;
            jämntButton.Enabled = isEnabled;
            uddaButton.Enabled = isEnabled;
            satsaTextBox.Enabled = isEnabled;
            LockInButton.Enabled = isEnabled;
        }
    }
}

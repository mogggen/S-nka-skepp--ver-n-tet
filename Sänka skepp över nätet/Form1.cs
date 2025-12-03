using System;
using System.Net;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Sänka_skepp_över_nätet
{
    //Plan markera vart de ska ligga
    public partial class FormKlient : Form
    {
        //placeringsvariabler
        bool first = true;
        bool isClicked = false;
        int length = 0;
        int shipPlaced = 0;

        Point p1;
        Point p2;
        const int LENGTH = 4;
        const int QUANTITY = 2;
        bool[,] ship = new bool[LENGTH, QUANTITY];

        bool Connected = false;



        //Spelvariabler
        bool myTurn = false;
        bool winning = false;
        bool[,] opponentShip = new bool[10, 10];

        Point torped = new Point(10, 10);



        //kontrollvariabler
        Panel[,] player = new Panel[10, 10];
        Panel[,] opponent = new Panel[10, 10];

        Label[,] lblPlayer = new Label[2, 10];
        Label[,] lblOpponent = new Label[2, 10];



        //kontrollstatus
        Color blankColor = Color.Black;
        Color shipColor = Color.GreenYellow;
        Color hitColor = Color.Red;
        Color missColor = Color.Gray;
        Color opponentColor = Color.White;







        //skicka
        TcpClient klient = new TcpClient();
        int KLIENTPORT;

        //Ta emot
        TcpClient Server = new TcpClient();
        TcpListener lyssnare;
        int SERVERPORT;

        public FormKlient()
        {
            InitializeComponent();
            lblShips.Text = $"Skepp placerade: {shipPlaced} / {ship.Length}";
            klient.NoDelay = true;
        }

        private void FormKlient_Load(object sender, EventArgs e)
        {
            int s = 20, p = 60, m = 3; //size, padding, margin

            player = new Panel[10, 10];
            opponent = new Panel[10, 10];
            Size = new Size(2 * (p + (s + m) * 10) + p, 4 * p + (s + m) * 10); //ändrar storleken på formen


            for (int y = 0; y < 10; y++)
            {
                //Players
                for (int x = 0; x < 10; x++)
                {
                    //Player
                    player[x, y] = new Panel()
                    {
                        Location = new Point(p + x * (s + m), 2 * p + y * (s + m)),
                        Size = new Size(s, s),
                        BackColor = blankColor,
                        Tag = new Point(x, y),
                    };
                    Controls.Add(player[x, y]);

                    player[x, y].MouseDown += Player_MouseDown;


                    //Opponent
                    opponent[x, y] = new Panel()
                    {
                        Location = new Point(p + p + (x + 10) * (s + m), 2 * p + y * (s + m)),
                        Size = new Size(s, s),
                        BackColor = Color.White,
                        Tag = new Point(x, y),
                    };
                    Controls.Add(opponent[x, y]);
                    opponent[x, y].MouseDown += Opponent_MouseDown;
                }


                //Player Labels
                lblPlayer[0, y] = new Label()
                {
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(p + y * (s + m), 2 * p - s - m),
                    Size = new Size(s, s),
                    Text = "" + (char)('A' + y),
                };
                Controls.Add(lblPlayer[0, y]);

                lblPlayer[1, y] = new Label()
                {
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(p - s, 2 * p + y * (s + m)),
                    Size = new Size(s, s),
                    Text = "" + y,
                };
                Controls.Add(lblPlayer[1, y]);


                //Opponent Labels
                lblPlayer[0, y] = new Label()
                {
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(2 * p + (y + 10) * (s + m), 2 * p - s - m),
                    Size = new Size(s, s),
                    Text = "" + (char)('A' + y),
                };
                Controls.Add(lblPlayer[0, y]);

                lblPlayer[1, y] = new Label()
                {
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(10 * (s + m) + 2 * p - s, 2 * p + y * (s + m)),
                    Size = new Size(s, s),
                    Text = "" + y,
                };
                Controls.Add(lblPlayer[1, y]);
            }
        }

        /// <summary>
        /// Returns a Boolean value indicating whether the coordinate has empty surrounding spaces
        /// </summary>
        private bool HasSpace(Point Position)
        {
            if (first)
            {
                first = false;
                return true;
            }
            Point p = Position;
            int t = 0;
            for (int y = -1; y < 2; y++)
                for (int x = -1; x < 2; x++)
                {
                    try
                    {
                        if (player[p.X + x, p.Y + y].BackColor == shipColor) t++;
                    }
                    catch { }
                }
            if (t == 0) return true;
            return false;
        }

        //Placera skeppen
        private void Player_MouseDown(object sender, MouseEventArgs e)
        {
            if (!Connected && !winning)
            {
                //setting starting point for ship
                if (!isClicked)
                {
                    p1 = (Point)((Panel)sender).Tag;
                    if (HasSpace(p1))
                    {
                        player[p1.X, p1.Y].BackColor = Color.LightGray;
                        isClicked = true;
                        length = 0;
                    }
                    else MessageBox.Show("Det måste finnas ett mellanrum mellan alla dina skepp");
                }

                //setting endpoint for ship and declearing a length to the ship
                else if (isClicked)
                {
                    player[p1.X, p1.Y].BackColor = blankColor;
                    p2 = (Point)((Panel)sender).Tag;
                    if (HasSpace(p2))
                    {
                        isClicked = false;

                        if (p1.X == p2.X)
                        {
                            length = Math.Abs(p2.Y - p1.Y) + 1;
                            if (p2.Y >= p1.Y)
                            {
                                if (AvalibleShip(length))
                                    for (int i = 0; i < length; i++)
                                    {
                                        player[p1.X, p1.Y + i].BackColor = shipColor;
                                        opponentShip[p1.X, p1.Y + i] = true;
                                    }

                                else MessageBox.Show($"Kunde ej placera båt av längd {length}");
                            }
                            else if (p2.Y < p1.Y)
                            {
                                if (AvalibleShip(length))
                                    for (int i = 0; i < length; i++)
                                    {
                                        player[p1.X, p1.Y - i].BackColor = shipColor;
                                        opponentShip[p1.X, p1.Y - i] = true;
                                    }

                                else MessageBox.Show($"Kunde ej placera båt av längd {length}");
                            }
                        }

                        else if (p1.Y == p2.Y)
                        {
                            length = Math.Abs(p2.X - p1.X) + 1;
                            if (p2.X >= p1.X)
                            {
                                if (AvalibleShip(length))
                                    for (int i = 0; i < length; i++)
                                    {
                                        player[p1.X + i, p1.Y].BackColor = shipColor;
                                        opponentShip[p1.X + i, p1.Y] = true;
                                    }

                                else MessageBox.Show($"Kunde ej placera båt av längd {length}");
                            }
                            else if (p2.X < p1.X)
                            {

                                if (AvalibleShip(length))
                                    for (int i = 0; i < length; i++)
                                    {
                                        player[p1.X - i, p1.Y].BackColor = shipColor;
                                        opponentShip[p1.X - i, p1.Y] = true;
                                    }

                                else MessageBox.Show($"Kunde ej placera båt av längd {length}");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Det måste finnas ett mellanrum mellan alla dina skepp");
                    }
                }
                else
                {
                    if (isClicked)
                    {
                        isClicked = true;
                        p1 = (Point)((Panel)sender).Tag;
                    }
                    else if (!isClicked)
                    {
                        isClicked = false;
                        p2 = (Point)((Panel)sender).Tag;
                    }
                    if (!HasSpace(p1) && !HasSpace(p2))
                        MessageBox.Show("Det måste finnas ett mellanrum mellan alla dina skepp");
                }
            }
        }

        private void Opponent_MouseDown(object sender, MouseEventArgs e)
        {
            if (Connected && myTurn && !winning)
            {
                torped = (Point)((Panel)sender).Tag;
                if (opponentShip[torped.X, torped.Y] && opponent[torped.X, torped.Y].BackColor == opponentColor)
                {
                    opponent[torped.X, torped.Y].BackColor = hitColor;
                    myTurn = true;
                    lblyourTurn.Visible = true;
                    lblOpponentTurn.Visible = false;
                    StartaSändning("" + torped.X + torped.Y + (myTurn ? "mintur" : "dintur"));
                }
                else
                {
                    myTurn = false;
                    opponent[torped.X, torped.Y].BackColor = missColor;
                    lblyourTurn.Visible = false;
                    lblOpponentTurn.Visible = true;
                    StartaSändning("" + torped.X + torped.Y + (myTurn ? "mintur" : "dintur"));
                }

                if (winning)
                {
                    tbxLog.AppendText("Du vann!\n");
                    BackColor = Color.Green;
                }

                //motståndaren vann
                
                if (shipPlaced > 0)
                {
                    int t = 0;
                    for (int y = 0; y < 10; y++)
                    {
                        for (int x = 0; x < 10; x++)
                        {
                            if (player[x, y].BackColor == shipColor) t++;
                        }
                    }
                    if (t == 0)
                    {
                        MessageBox.Show("Du Förlorade!");
                        BackColor = Color.Red;
                        winning = true;
                    }
                }
            }
        }

        /// <summary>
        /// Returns a Boolean value indicating weather there is avalible.
        /// </summary>
        private bool AvalibleShip(int Length)
        {
            if (Length > LENGTH) return false;

            for (int i = 0; i < 2; i++)
            {
                if (ship[length - 1, i] == false)
                {
                    ship[length - 1, i] = true;
                    shipPlaced++;
                    lblShips.Text = $"Skepp placerade: {shipPlaced} / {ship.Length}";
                    if (shipPlaced == ship.Length)
                    {
                        btnConnect.Enabled = true;
                    }
                    return true;
                }
            }
            return false;
        }




        //server
        private void BtnStartaServer_Click(object sender, EventArgs e)
        {
            SERVERPORT = int.Parse(TbxServerPort.Text);
            try
            {
                lyssnare = new TcpListener(IPAddress.Any, SERVERPORT);
                lyssnare.Start();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, Text);
                return;
            }
            tbxLog.AppendText("Serverstatus: Online\n");
            btnStartaServer.Enabled = false;
            StartaMottagning();
        }

        public async void StartaMottagning()
        {
            try
            {
                Server = await lyssnare.AcceptTcpClientAsync();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, Text);
                return;
            }

            StartaLäsning(Server);
        }

        public async void StartaLäsning(TcpClient K)
        {
            byte[] inData = new byte[1024];
            int n;
            try
            {
                //{X}{Y}{vinst}
                n = await K.GetStream().ReadAsync(inData, 0, inData.Length);
            }
            catch
            {
                tbxLog.AppendText($"[{DateTime.Now.ToShortTimeString()}]: {lyssnare.LocalEndpoint} lämnade servern\n");
                return;
            }
            string meddelande = Encoding.Unicode.GetString(inData, 0, n);

            if (!Connected)
            {
                for (int y = 0; y < 10; y++)
                {
                    for (int x = 0; x < 10; x++)
                    {
                        if (meddelande.Contains($"{x}{y}T"))
                        {
                            opponentShip[x, y] = true;
                        }
                        else if (meddelande.Contains($"{x}{y}F"))
                        {
                            opponentShip[x, y] = false;
                        }
                    }
                }
                tbxLog.AppendText($"[{DateTime.Now.ToShortTimeString()}]: {lyssnare.LocalEndpoint} anslöt till servern\n");
                lblyourTurn.Visible = true;
                lblOpponentTurn.Visible = false;
                Connected = true;
            }
            myTurn = meddelande.Contains("dintur") ? true : false;

            if (!meddelande.Contains("F"))
            {
                int x = int.Parse(meddelande.Substring(0, 1));
                int y = int.Parse(meddelande.Substring(1, 1));

                if (myTurn)
                {
                    lblyourTurn.Visible = true;
                    lblOpponentTurn.Visible = false;
                    player[x, y].BackColor = missColor;
                }

                else
                {
                    lblyourTurn.Visible = false;
                    lblOpponentTurn.Visible = true;
                    player[x, y].BackColor = hitColor;
                }
            }
            StartaLäsning(K);
        }

        

        //klient
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            KLIENTPORT = int.Parse(TbxKlientPort.Text);
            if (!klient.Connected)
            {
                StartaAnslutning();
                btnConnect.Enabled = false;
                btnRestart.Enabled = false;
            }
        }

        public async void StartaAnslutning()
        {
            try
            {
                IPAddress adress = IPAddress.Parse(TbxAdress.Text);
                await klient.ConnectAsync(adress, KLIENTPORT);
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, Text);
            }
            string positioner = "";
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    if (player[x, y].BackColor == shipColor) positioner += $"{x}{y}T";
                    else positioner += $"{x}{y}F";
                }
            }
            StartaSändning(positioner + (myTurn ? "mintur" : "dintur"));
        }

        public async void StartaSändning(string meddelande)
        {
            if (Connected)
            {
                int t = 0;
                for (int y = 0; y < 10; y++)
                {
                    for (int x = 0; x < 10; x++)
                    {
                        if (opponent[x, y].BackColor == hitColor) t++;
                    }
                }
                if (t == 20) winning = true;
            }

            byte[] utdata = Encoding.Unicode.GetBytes(meddelande);

            try
            {
                //{X}{Y}{vinst}
                await klient.GetStream().WriteAsync(utdata, 0, utdata.Length);
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, Text);
                return;
            }
        }

        private void Restart_Click(object sender, EventArgs e)
        {
            if (!Connected)
            {
                for (int y = 0; y < 10; y++)
                    for (int x = 0; x < 10; x++)
                        player[x, y].BackColor = blankColor;
                ship = new bool[LENGTH, QUANTITY];
                shipPlaced = 0;
                lblShips.Text = $"Skepp placerade: {shipPlaced} / {ship.Length}";
                btnConnect.Enabled = true;
            }
        }
    }
}
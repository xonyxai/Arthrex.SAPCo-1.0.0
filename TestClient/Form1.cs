using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using wcfSAPConnectorLib;
using Arthrex.MOS.Core.Models;

namespace TestClient
{
  
    public partial class Form1 : Form
    {
        private SapRfcLib _sapConnector = new SapRfcLib();



        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            _sapConnector.OpenSession();

            var order = _sapConnector.GetProductionOrderDetail("000001344688");

            _sapConnector.CloseSession();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            _sapConnector.OpenSession();

             _sapConnector.GetDocument();

            _sapConnector.CloseSession();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                var timeTicket = new Confirmation()
                {
                    PostingDate = DateTime.Now,
                    WorkOrder = "1357180",
                    Operation = "0010",
                    UserName = null,
                    EmployeeCnt = 2,
                    PlantCode = "1200",
                    ConfirmationUnits = "EA",
                    Yield = 20,
                    Scrap = 0,
                    Rework = 0,
                    ScrapReasonCode = null,
                    CreatedBy = "harrist",
                    ConfirmationTxt = "This is a test for GOODSMOVEMENTS",
                    Final_Conf = true,
                    Backflush = true,
                };


                _sapConnector.OpenSession();

                _sapConnector.ProductionConfirmation(timeTicket);

                _sapConnector.CloseSession();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            _sapConnector.OpenSession();

            _sapConnector.CanceConfirmation("0002414706", "00000001");

            _sapConnector.CloseSession();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            _sapConnector.OpenSession();

            _sapConnector.ReadTable();

            _sapConnector.CloseSession();
        }

        private void button6_Click(object sender, EventArgs e)
        {

            _sapConnector.OpenSession();

            _sapConnector.GetStockSLocBin("1200", "P10-0068-02");

            _sapConnector.CloseSession();

        }
    }
}

/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 09:00
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista5
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void BtnverificarClick(object sender, EventArgs e)
		{
			
    double nun1;

    nun1 = double.Parse(txtnumero.Text);

    if (nun1 < 0)
    {
        MessageBox.Show("Negativo");
    }
    else if (nun1 > 0)
    {
        MessageBox.Show("Positivo");
    }
    else
    {
        MessageBox.Show("nulo");
    }
}
				
		}
	
	}
		
	
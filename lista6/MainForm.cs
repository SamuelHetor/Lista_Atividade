/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 10:11
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista6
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
		void Button1Click(object sender, EventArgs e)
		{
			int nun1;
		
		nun1 = int.Parse(txtnumero.Text);
		 if (nun1 % 3 == 0 && nun1 % 7 == 0)
        {
		 	{MessageBox.Show("O número é divisível por 3 e por 7 ao mesmo tempo.");}
        }
        else
        {
        	{MessageBox.Show("O número NÃO é divisível por 3 e por 7 ao mesmo tempo.");}
		
		}
		}
	}
}


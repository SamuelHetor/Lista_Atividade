/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 11:45
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista_10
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
	//Infantil A, de 5 a 7 anos; Infantil B, de 8 a 10 anos; Juvenil A, de 11 a 13 anos;Juvenil B, de 14 a 17 anos; Sênior, maiores de 18 anos.
	
	int n1;
	
	n1 = int.Parse(txtnumero.Text);
	if (n1 >= 5 && n1 <= 7)
	{
		lblresultado.Text = "Infantil A";
	}
	else if (n1 >= 7 && n1 <= 10)
	{
		lblresultado.Text = "Infantil B";
	}
	else if (n1 >= 11 && n1 <= 13)
	{
		lblresultado.Text = "Juvenil A";
	}
	else if (n1 >= 14 && n1 <= 17)
	{
		lblresultado.Text = "Juvenil B";		
	}
	else if (n1 > 18)
	{
		lblresultado.Text = "Sênior";
	}
	}
		
	}
}

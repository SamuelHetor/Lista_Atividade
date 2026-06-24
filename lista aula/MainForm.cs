/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 08:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista_aula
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
			int nun1;
			int resultado;
			
			
			nun1 = int.Parse(txtnumero.Text);
		
			if (nun1 >20)
	{
		 resultado = nun1 / 2;
        lblresultado.Text = resultado.ToString();
	} 
			else{MessageBox.Show("Numero Invalido para a divisão");
		
	}
	
		}
	}
}

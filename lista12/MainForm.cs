/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 23/06/2026
 * Time: 08:57
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista12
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
			int idade;
			idade = int.Parse(txtidade.Text);
			
		     string resposta;
		     resposta = txtcnh.Text;
		     
			if (idade >= 18 && resposta == "Sim" )
			{
				lblresultado.Text = "Você está apto a dirigir!";
			}
			else
			{
				lblresultado.Text = "Você não está apto a dirigir!";
			}
		}
		
	}
}

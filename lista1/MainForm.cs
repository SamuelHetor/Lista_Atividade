/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:32
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista1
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
	 int numero;

    if (int.TryParse(txtNumero.Text, out numero))
    {
        if (numero % 2 == 0)
        {
            lblResultado.Text = "Resultado: O número é PAR.";
        }
        else
        {
            lblResultado.Text = "Resultado: O número é ÍMPAR.";
        }
    }
    else
    {
        lblResultado.Text = "Digite um número inteiro válido.";
    }
		}
		
	}
}

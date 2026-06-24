/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 08:19
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista_8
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
    int n1;
    int n2;
    int n3;

    n1 = int.Parse(txtnumero1.Text);
    n2 = int.Parse(txtnumero2.Text);
    n3 = int.Parse(txtnumero3.Text);

    if (n1 > n2 && n1 > n3)
    {
        lblresultado.Text = n1.ToString();
    }
    else if (n2 > n1 && n2 > n3)
    {
        lblresultado.Text = n2.ToString();
    }
    else if (n3 > n1 && n3 > n2)
    {
        lblresultado.Text = n3.ToString();
    }
    else
    {
        MessageBox.Show("Existem números iguais.");
    }
}
}
}

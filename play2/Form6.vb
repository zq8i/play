Public Class Form6
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer1.Enabled = True

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Timer2.Enabled = True
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Timer3.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Timer4.Enabled = True
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Timer5.Enabled = True
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Timer6.Enabled = True
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Timer7.Enabled = True
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Timer8.Enabled = True
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Timer9.Enabled = True
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Timer10.Enabled = True
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Timer11.Enabled = True
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Timer12.Enabled = True
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Timer13.Enabled = True
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Timer14.Enabled = True
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Timer15.Enabled = True
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Timer16.Enabled = True
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Timer17.Enabled = True
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        Timer18.Enabled = True
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        Timer19.Enabled = True
    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click
        Timer20.Enabled = True
    End Sub

    Private Sub Button21_Click(sender As Object, e As EventArgs) Handles Button21.Click
        Timer21.Enabled = True
    End Sub

    Private Sub Button22_Click(sender As Object, e As EventArgs) Handles Button22.Click
        Timer22.Enabled = True
    End Sub

    Private Sub Button23_Click(sender As Object, e As EventArgs) Handles Button23.Click
        Timer23.Enabled = True
    End Sub

    Private Sub Button24_Click(sender As Object, e As EventArgs) Handles Button24.Click
        Timer24.Enabled = True
    End Sub

    Private Sub Button25_Click(sender As Object, e As EventArgs) Handles Button25.Click
        Timer25.Enabled = True
    End Sub

    Private Sub Button26_Click(sender As Object, e As EventArgs) Handles Button26.Click
        Timer26.Enabled = True
    End Sub

    Private Sub Button27_Click(sender As Object, e As EventArgs) Handles Button27.Click
        Timer27.Enabled = True
    End Sub

    Private Sub Button28_Click(sender As Object, e As EventArgs) Handles Button28.Click
        Timer28.Enabled = True
    End Sub

    Private Sub Button29_Click(sender As Object, e As EventArgs) Handles Button29.Click
        Timer29.Enabled = True
    End Sub

    Private Sub Button30_Click(sender As Object, e As EventArgs) Handles Button30.Click
        Timer30.Enabled = True
    End Sub

    Private Sub Button31_Click(sender As Object, e As EventArgs) Handles Button31.Click
        Timer31.Enabled = True
    End Sub

    Private Sub Button32_Click(sender As Object, e As EventArgs) Handles Button32.Click
        Timer32.Enabled = True
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Button1.Visible = False
        PictureBox1.Visible = True
        Label1.Text += 1
        If Label1.Text = 5 Then
            Button1.Visible = True
            PictureBox1.Visible = False
            Timer1.Stop()
            Label1.Text = 0

        End If
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Button2.Visible = False
        PictureBox2.Visible = True
        Label2.Text += 1
        If Label2.Text = 5 Then
            Button2.Visible = True
            PictureBox2.Visible = False
            Timer2.Stop()
            Label2.Text = 0

        End If
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        Button3.Visible = False
        PictureBox3.Visible = True
        Label3.Text += 1
        If Label3.Text = 5 Then
            Button3.Visible = True
            PictureBox3.Visible = False
            Timer3.Stop()
            Label3.Text = 0

        End If
    End Sub

    Private Sub Timer4_Tick(sender As Object, e As EventArgs) Handles Timer4.Tick
        Button4.Visible = False
        PictureBox4.Visible = True
        Label4.Text += 1
        If Label4.Text = 5 Then
            Button4.Visible = True
            PictureBox4.Visible = False
            Timer4.Stop()
            Label4.Text = 0

        End If
    End Sub

    Private Sub Timer5_Tick(sender As Object, e As EventArgs) Handles Timer5.Tick
        Button5.Visible = False
        PictureBox5.Visible = True
        Label5.Text += 1
        If Label5.Text = 5 Then
            Button5.Visible = True
            PictureBox5.Visible = False
            Timer5.Stop()
            Label5.Text = 0

        End If
    End Sub

    Private Sub Timer6_Tick(sender As Object, e As EventArgs) Handles Timer6.Tick
        Button6.Visible = False
        PictureBox6.Visible = True
        Label6.Text += 1
        If Label6.Text = 5 Then
            Button6.Visible = True
            PictureBox6.Visible = False
            Timer6.Stop()
            Label6.Text = 0

        End If
    End Sub

    Private Sub Timer7_Tick(sender As Object, e As EventArgs) Handles Timer7.Tick
        Button7.Visible = False
        PictureBox7.Visible = True
        Label7.Text += 1
        If Label7.Text = 5 Then
            Button7.Visible = True
            PictureBox7.Visible = False
            Timer7.Stop()
            Label7.Text = 0

        End If
    End Sub

    Private Sub Timer8_Tick(sender As Object, e As EventArgs) Handles Timer8.Tick
        Button8.Visible = False
        PictureBox8.Visible = True
        Label8.Text += 1
        If Label8.Text = 5 Then
            Button8.Visible = True
            PictureBox8.Visible = False
            Timer8.Stop()
            Label8.Text = 0

        End If
    End Sub

    Private Sub Timer9_Tick(sender As Object, e As EventArgs) Handles Timer9.Tick
        Button9.Visible = False
        PictureBox9.Visible = True
        Label9.Text += 1
        If Label9.Text = 5 Then
            Button9.Visible = True
            PictureBox9.Visible = False
            Timer9.Stop()
            Label9.Text = 0

        End If
    End Sub

    Private Sub Timer10_Tick(sender As Object, e As EventArgs) Handles Timer10.Tick
        Button10.Visible = False
        PictureBox10.Visible = True
        Label10.Text += 1
        If Label10.Text = 5 Then
            Button10.Visible = True
            PictureBox10.Visible = False
            Timer10.Stop()
            Label10.Text = 0

        End If
    End Sub

    Private Sub Timer11_Tick(sender As Object, e As EventArgs) Handles Timer11.Tick
        Button11.Visible = False
        PictureBox11.Visible = True
        Label11.Text += 1
        If Label11.Text = 5 Then
            Button11.Visible = True
            PictureBox11.Visible = False
            Timer11.Stop()
            Label11.Text = 0

        End If
    End Sub

    Private Sub Timer12_Tick(sender As Object, e As EventArgs) Handles Timer12.Tick
        Button12.Visible = False
        PictureBox12.Visible = True
        Label12.Text += 1
        If Label12.Text = 5 Then
            Button12.Visible = True
            PictureBox12.Visible = False
            Timer12.Stop()
            Label12.Text = 0

        End If
    End Sub

    Private Sub Timer13_Tick(sender As Object, e As EventArgs) Handles Timer13.Tick
        Button13.Visible = False
        PictureBox13.Visible = True
        Label13.Text += 1
        If Label13.Text = 5 Then
            Button13.Visible = True
            PictureBox13.Visible = False
            Timer13.Stop()
            Label13.Text = 0

        End If
    End Sub

    Private Sub Timer14_Tick(sender As Object, e As EventArgs) Handles Timer14.Tick
        Button14.Visible = False
        PictureBox14.Visible = True
        Label14.Text += 1
        If Label14.Text = 5 Then
            Button14.Visible = True
            PictureBox14.Visible = False
            Timer14.Stop()
            Label14.Text = 0

        End If
    End Sub

    Private Sub Timer15_Tick(sender As Object, e As EventArgs) Handles Timer15.Tick
        Button15.Visible = False
        PictureBox15.Visible = True
        Label15.Text += 1
        If Label15.Text = 5 Then
            Button15.Visible = True
            PictureBox15.Visible = False
            Timer15.Stop()
            Label15.Text = 0

        End If
    End Sub

    Private Sub Timer16_Tick(sender As Object, e As EventArgs) Handles Timer16.Tick
        Button16.Visible = False
        PictureBox16.Visible = True
        Label16.Text += 1
        If Label16.Text = 5 Then
            Button16.Visible = True
            PictureBox16.Visible = False
            Timer16.Stop()
            Label16.Text = 0

        End If
    End Sub

    Private Sub Timer17_Tick(sender As Object, e As EventArgs) Handles Timer17.Tick
        Button17.Visible = False
        PictureBox17.Visible = True
        Label17.Text += 1
        If Label17.Text = 5 Then
            Button17.Visible = True
            PictureBox17.Visible = False
            Timer17.Stop()
            Label17.Text = 0

        End If
    End Sub

    Private Sub Timer18_Tick(sender As Object, e As EventArgs) Handles Timer18.Tick
        Button18.Visible = False
        PictureBox18.Visible = True
        Label18.Text += 1
        If Label18.Text = 5 Then
            Button18.Visible = True
            PictureBox18.Visible = False
            Timer18.Stop()
            Label18.Text = 0

        End If
    End Sub

    Private Sub Timer19_Tick(sender As Object, e As EventArgs) Handles Timer19.Tick
        Button19.Visible = False
        PictureBox19.Visible = True
        Label19.Text += 1
        If Label19.Text = 5 Then
            Button19.Visible = True
            PictureBox19.Visible = False
            Timer19.Stop()
            Label19.Text = 0

        End If
    End Sub

    Private Sub Timer20_Tick(sender As Object, e As EventArgs) Handles Timer20.Tick
        Button20.Visible = False
        PictureBox20.Visible = True
        Label20.Text += 1
        If Label20.Text = 5 Then
            Button20.Visible = True
            PictureBox20.Visible = False
            Timer20.Stop()
            Label20.Text = 0

        End If
    End Sub

    Private Sub Timer21_Tick(sender As Object, e As EventArgs) Handles Timer21.Tick
        Button21.Visible = False
        PictureBox21.Visible = True
        Label21.Text += 1
        If Label21.Text = 5 Then
            Button21.Visible = True
            PictureBox21.Visible = False
            Timer21.Stop()
            Label21.Text = 0

        End If
    End Sub

    Private Sub Timer22_Tick(sender As Object, e As EventArgs) Handles Timer22.Tick
        Button22.Visible = False
        PictureBox22.Visible = True
        Label22.Text += 1
        If Label22.Text = 5 Then
            Button22.Visible = True
            PictureBox22.Visible = False
            Timer22.Stop()
            Label22.Text = 0

        End If
    End Sub

    Private Sub Timer23_Tick(sender As Object, e As EventArgs) Handles Timer23.Tick
        Button23.Visible = False
        PictureBox23.Visible = True
        Label23.Text += 1
        If Label23.Text = 5 Then
            Button23.Visible = True
            PictureBox23.Visible = False
            Timer23.Stop()
            Label23.Text = 0

        End If
    End Sub

    Private Sub Timer24_Tick(sender As Object, e As EventArgs) Handles Timer24.Tick
        Button24.Visible = False
        PictureBox24.Visible = True
        Label24.Text += 1
        If Label24.Text = 5 Then
            Button24.Visible = True
            PictureBox24.Visible = False
            Timer24.Stop()
            Label24.Text = 0

        End If
    End Sub

    Private Sub Timer25_Tick(sender As Object, e As EventArgs) Handles Timer25.Tick
        Button25.Visible = False
        PictureBox25.Visible = True
        Label25.Text += 1
        If Label25.Text = 5 Then
            Button25.Visible = True
            PictureBox25.Visible = False
            Timer25.Stop()
            Label25.Text = 0

        End If
    End Sub

    Private Sub Timer26_Tick(sender As Object, e As EventArgs) Handles Timer26.Tick
        Button26.Visible = False
        PictureBox26.Visible = True
        Label26.Text += 1
        If Label26.Text = 5 Then
            Button26.Visible = True
            PictureBox26.Visible = False
            Timer26.Stop()
            Label26.Text = 0

        End If
    End Sub

    Private Sub Timer27_Tick(sender As Object, e As EventArgs) Handles Timer27.Tick
        Button27.Visible = False
        PictureBox27.Visible = True
        Label27.Text += 1
        If Label27.Text = 5 Then
            Button27.Visible = True
            PictureBox27.Visible = False
            Timer27.Stop()
            Label27.Text = 0

        End If
    End Sub

    Private Sub Timer28_Tick(sender As Object, e As EventArgs) Handles Timer28.Tick
        Button28.Visible = False
        PictureBox28.Visible = True
        Label28.Text += 1
        If Label28.Text = 5 Then
            Button28.Visible = True
            PictureBox28.Visible = False
            Timer28.Stop()
            Label28.Text = 0

        End If
    End Sub

    Private Sub Timer29_Tick(sender As Object, e As EventArgs) Handles Timer29.Tick
        Button29.Visible = False
        PictureBox29.Visible = True
        Label29.Text += 1
        If Label29.Text = 5 Then
            Button29.Visible = True
            PictureBox29.Visible = False
            Timer29.Stop()
            Label29.Text = 0

        End If
    End Sub

    Private Sub Timer30_Tick(sender As Object, e As EventArgs) Handles Timer30.Tick
        Button30.Visible = False
        PictureBox30.Visible = True
        Label30.Text += 1
        If Label30.Text = 5 Then
            Button30.Visible = True
            PictureBox30.Visible = False
            Timer30.Stop()
            Label30.Text = 0

        End If
    End Sub

    Private Sub Timer31_Tick(sender As Object, e As EventArgs) Handles Timer31.Tick
        Button31.Visible = False
        PictureBox31.Visible = True
        Label31.Text += 1
        If Label31.Text = 5 Then
            Button31.Visible = True
            PictureBox31.Visible = False
            Timer31.Stop()
            Label31.Text = 0

        End If
    End Sub

    Private Sub Timer32_Tick(sender As Object, e As EventArgs) Handles Timer32.Tick
        Button32.Visible = False
        PictureBox32.Visible = True
        Label32.Text += 1
        If Label32.Text = 5 Then
            Button32.Visible = True
            PictureBox32.Visible = False
            Timer32.Stop()
            Label32.Text = 0

        End If
    End Sub

    Private Sub Timer33_Tick(sender As Object, e As EventArgs) Handles Timer33.Tick
        Label33.Text -= 1

        If Button1.Visible = False And Button31.Visible = False Then
            Timer1.Stop()
            Timer31.Stop()
            Button1.Visible = False
            Button31.Visible = False

        End If
        If Button2.Visible = False And Button16.Visible = False Then
            Timer2.Stop()
            Timer16.Stop()
            Button2.Visible = False
            Button16.Visible = False

        End If
        If Button3.Visible = False And Button32.Visible = False Then
            Timer3.Stop()
            Timer32.Stop()
            Button3.Visible = False
            Button32.Visible = False

        End If
        If Button4.Visible = False And Button14.Visible = False Then
            Timer4.Stop()
            Timer14.Stop()
            Button4.Visible = False
            Button14.Visible = False

        End If
        If Button5.Visible = False And Button15.Visible = False Then
            Timer5.Stop()
            Timer15.Stop()
            Button5.Visible = False
            Button15.Visible = False

        End If
        If Button6.Visible = False And Button10.Visible = False Then
            Timer6.Stop()
            Timer10.Stop()
            Button6.Visible = False
            Button10.Visible = False

        End If
        If Button7.Visible = False And Button25.Visible = False Then
            Timer7.Stop()
            Timer25.Stop()
            Button7.Visible = False
            Button25.Visible = False

        End If
        If Button8.Visible = False And Button23.Visible = False Then
            Timer8.Stop()
            Timer23.Stop()
            Button8.Visible = False
            Button23.Visible = False

        End If
        If Button9.Visible = False And Button19.Visible = False Then
            Timer9.Stop()
            Timer19.Stop()
            Button9.Visible = False
            Button19.Visible = False

        End If

        If Button11.Visible = False And Button29.Visible = False Then
            Timer11.Stop()
            Timer29.Stop()
            Button11.Visible = False
            Button29.Visible = False

        End If
        If Button12.Visible = False And Button22.Visible = False Then
            Timer12.Stop()
            Timer22.Stop()
            Button12.Visible = False
            Button22.Visible = False

        End If
        If Button13.Visible = False And Button28.Visible = False Then
            Timer13.Stop()
            Timer28.Stop()
            Button13.Visible = False
            Button28.Visible = False

        End If
        If Button17.Visible = False And Button30.Visible = False Then
            Timer17.Stop()
            Timer30.Stop()
            Button17.Visible = False
            Button30.Visible = False

        End If
        If Button18.Visible = False And Button26.Visible = False Then
            Timer18.Stop()
            Timer26.Stop()
            Button18.Visible = False
            Button26.Visible = False

        End If
        If Button20.Visible = False And Button24.Visible = False Then
            Timer20.Stop()
            Timer24.Stop()
            Button20.Visible = False
            Button24.Visible = False

        End If
        If Button21.Visible = False And Button27.Visible = False Then
            Timer21.Stop()
            Timer27.Stop()
            Button21.Visible = False
            Button27.Visible = False

        End If
        If Button1.Visible = False And Button2.Visible = False And Button3.Visible = False And Button4.Visible = False And Button5.Visible = False And Button6.Visible = False And Button7.Visible = False And Button8.Visible = False And Button9.Visible = False And Button10.Visible = False And Button11.Visible = False And Button12.Visible = False And Button13.Visible = False And Button14.Visible = False And Button15.Visible = False And Button16.Visible = False And Button17.Visible = False And Button18.Visible = False And Button19.Visible = False And Button20.Visible = False And Button21.Visible = False And Button22.Visible = False And Button23.Visible = False And Button24.Visible = False And Button25.Visible = False And Button26.Visible = False And Button27.Visible = False And Button28.Visible = False And Button29.Visible = False And Button30.Visible = False And Button31.Visible = False And Button2.Visible = False Then
            Timer33.Stop()
            MessageBox.Show("احسنت،  لقد انهيت المستوى")

        End If
        If Label33.Text = 0 Then
            Timer33.Stop()
            MessageBox.Show("انتهاء الوقت

اعد المحاوله")
            Form2.Show()
            Me.Close()

        End If
    End Sub

    Private Sub Button33_Click(sender As Object, e As EventArgs) Handles Button33.Click
        Form2.Show()
        Me.Close()

    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer33.Start()

    End Sub
End Class
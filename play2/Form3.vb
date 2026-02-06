Public Class Form3
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Button1.Visible = False
        PictureBox1.Visible = True
        Label1.Text += 1
        If Label1.Text = 4 Then
            Button1.Visible = True
            PictureBox1.Visible = False
            Timer1.Stop()
            Label1.Text = 0
        End If
    End Sub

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

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Button2.Visible = False
        PictureBox2.Visible = True
        Label2.Text += 1
        If Label2.Text = 4 Then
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
        If Label3.Text = 4 Then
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
        If Label4.Text = 4 Then
            Button4.Visible = True
            PictureBox4.Visible = False
            Timer4.Stop()
            Label4.Text = 0
        End If
    End Sub

    Private Sub Timer5_Tick(sender As Object, e As EventArgs) Handles Timer5.Tick
        Label5.Text -= 1

        If Button1.Visible = False And Button4.Visible = False Then
            Timer1.Stop()
            Timer4.Stop()

            Button1.Visible = False
            Button4.Visible = False

        End If

        If Button2.Visible = False And Button3.Visible = False Then
            Timer2.Stop()
            Timer3.Stop()
            Button2.Visible = False
            Button3.Visible = False


        End If

        If Button1.Visible = False And Button2.Visible = False And Button3.Visible = False And Button4.Visible = False Then
            Timer5.Stop()
            MessageBox.Show("احسنت، لقد انهيت المستوى")
            Button6.Enabled = True
        Else
            Button6.Enabled = False
        End If

        If Label5.Text = 0 Then
            Timer5.Stop()
            MessageBox.Show("انتهاء الوقت 

اعد المحاوله")
            Form2.Show()
            Me.Close()

        End If
    End Sub

    Private Sub Timer6_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer5.Start()

    End Sub

    Private Sub Timer7_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form2.Show()
        Me.Close()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form4.Show()
        Me.Close()

    End Sub

    Private Sub Timer6_Tick_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub
End Class
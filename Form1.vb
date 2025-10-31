Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTranslation.Font = New Font("Segoe UI", 16, FontStyle.Bold)

        btnSinister.ForeColor = Color.Red
        btnMedium.ForeColor = Color.Blue
        btnDexter.ForeColor = Color.Green
        btnExit.ForeColor = Color.DarkMagenta

        btnSinister.BackColor = Color.LightPink
        btnMedium.BackColor = Color.LightBlue
        btnDexter.BackColor = Color.LightGreen

    End Sub

    Private Sub btnSinister_Click(sender As Object, e As EventArgs) Handles btnSinister.Click
        lblTranslation.Text = "Left"
        lblTranslation.ForeColor = Color.Red
    End Sub

    Private Sub btnMedium_Click(sender As Object, e As EventArgs) Handles btnMedium.Click
        lblTranslation.Text = "Middle"
        lblTranslation.ForeColor = Color.Blue
    End Sub

    Private Sub btnDexter_Click(sender As Object, e As EventArgs) Handles btnDexter.Click
        lblTranslation.Text = "Right"
        lblTranslation.ForeColor = Color.Green
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

End Class

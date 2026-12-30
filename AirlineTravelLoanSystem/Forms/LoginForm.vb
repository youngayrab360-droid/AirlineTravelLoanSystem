Imports System.Drawing
Imports System.Windows.Forms

Public Class LoginForm
    Inherits Form

    Private ReadOnly txtUsername As New TextBox()
    Private ReadOnly txtPassword As New TextBox()
    Private ReadOnly btnLogin As New Button()

    Public Sub New()
        Me.Text = "Airline Travel Loan System - Login"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(640, 480)
        Me.MinimumSize = New Size(520, 390)
        Me.BackColor = Color.FromArgb(244, 247, 251)
        Me.Font = New Font("Segoe UI", 10.0F)

        Dim heading As New Label With {
            .Text = "AIRLINE TRAVEL LOAN SYSTEM",
            .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(25, 55, 90),
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Dock = DockStyle.Top,
            .Height = 75
        }

        Dim panel As New TableLayoutPanel With {
            .ColumnCount = 2,
            .RowCount = 4,
            .Width = 410,
            .Height = 190,
            .Anchor = AnchorStyles.None,
            .Padding = New Padding(12)
        }
        panel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        panel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.0F))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 30))

        txtUsername.Dock = DockStyle.Fill
        txtUsername.MaxLength = 50
        txtPassword.Dock = DockStyle.Fill
        txtPassword.MaxLength = 50
        txtPassword.UseSystemPasswordChar = True

        btnLogin.Text = "LOGIN"
        btnLogin.Dock = DockStyle.Fill
        btnLogin.Height = 42
        btnLogin.BackColor = Color.FromArgb(28, 92, 150)
        btnLogin.ForeColor = Color.White
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        AddHandler btnLogin.Click, AddressOf LoginUser
        AddHandler txtPassword.KeyDown, AddressOf PasswordKeyDown

        panel.Controls.Add(New Label With {.Text = "Username", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
        panel.Controls.Add(txtUsername, 1, 0)
        panel.Controls.Add(New Label With {.Text = "Password", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 1)
        panel.Controls.Add(txtPassword, 1, 1)
        panel.Controls.Add(btnLogin, 1, 2)

        Dim hint As New Label With {
            .Text = "Authorised personnel only",
            .ForeColor = Color.DimGray,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        panel.Controls.Add(hint, 0, 3)
        panel.SetColumnSpan(hint, 2)

        Dim card As New Panel With {.Size = New Size(460, 300)}
        panel.Dock = DockStyle.Top
        panel.Padding = New Padding(25, 10, 25, 10)
        panel.Height = 210
        card.Controls.Add(panel)
        card.Controls.Add(heading)
        CenterCard(Me, card)
    End Sub

    Private Sub PasswordKeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            LoginUser(sender, EventArgs.Empty)
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub LoginUser(sender As Object, e As EventArgs)
        If txtUsername.Text.Trim() = "airlineadmin" AndAlso txtPassword.Text = "travel300" Then
            txtPassword.Clear()
            Me.Hide()
            Using dashboard As New DashboardForm()
                dashboard.ShowDialog()
            End Using
            Me.Show()
            txtUsername.Focus()
        Else
            MessageBox.Show("Invalid Login Credentials", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub
End Class

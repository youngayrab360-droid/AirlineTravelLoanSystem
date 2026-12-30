Imports System.Drawing
Imports System.Windows.Forms

Public Class DashboardForm
    Inherits Form

    Public Sub New()
        Me.Text = "Airline Travel Loan System - Dashboard"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(760, 500)
        Me.MinimumSize = New Size(680, 450)
        Me.BackColor = Color.FromArgb(244, 247, 251)
        Me.Font = New Font("Segoe UI", 10.0F)

        Dim heading As New Label With {
            .Text = "MAIN DASHBOARD",
            .Dock = DockStyle.Top,
            .Height = 80,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 23.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(25, 55, 90)
        }

        Dim subtitle As New Label With {
            .Text = "Select an operational module to continue",
            .Dock = DockStyle.Top,
            .Height = 35,
            .TextAlign = ContentAlignment.TopCenter,
            .ForeColor = Color.DimGray
        }

        Dim menu As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .Padding = New Padding(0, 10, 0, 0)
        }

        Dim btnBilling = CreateMenuButton("AIRLINE TICKET BILLING", Color.FromArgb(74, 127, 181))
        Dim btnLoan = CreateMenuButton("TRAVEL LOAN MANAGEMENT", Color.FromArgb(72, 150, 138))
        Dim btnLogout = CreateMenuButton("LOGOUT", Color.FromArgb(196, 112, 112))

        AddHandler btnBilling.Click, Sub()
                                         Using f As New AirlineBillingForm()
                                             f.ShowDialog(Me)
                                         End Using
                                     End Sub
        AddHandler btnLoan.Click, Sub()
                                      Using f As New TravelLoanForm()
                                          f.ShowDialog(Me)
                                      End Using
                                  End Sub
        AddHandler btnLogout.Click, Sub() Me.Close()

        menu.Controls.Add(btnBilling)
        menu.Controls.Add(btnLoan)
        menu.Controls.Add(btnLogout)

        Dim card As New Panel With {.Size = New Size(440, 370)}
        card.Controls.Add(menu)
        card.Controls.Add(subtitle)
        card.Controls.Add(heading)
        CenterCard(Me, card)
    End Sub

    Private Function CreateMenuButton(caption As String, buttonColor As Color) As Button
        Return New Button With {
            .Text = caption,
            .Width = 330,
            .Height = 58,
            .Margin = New Padding(55, 8, 55, 8),
            .BackColor = buttonColor,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
    End Function
End Class

Imports System.Drawing
Imports System.Windows.Forms

Public Class AirlineBillingForm
    Inherits Form

    Private ReadOnly txtPassenger As New TextBox()
    Private ReadOnly cboTravelClass As New ComboBox()
    Private ReadOnly nudPassengers As New NumericUpDown()
    Private ReadOnly chkBaggage As New CheckBox()
    Private ReadOnly chkMeal As New CheckBox()
    Private ReadOnly chkPriority As New CheckBox()
    Private ReadOnly lblTicket As New Label()
    Private ReadOnly lblServices As New Label()
    Private ReadOnly lblSubtotal As New Label()
    Private ReadOnly lblVat As New Label()
    Private ReadOnly lblFinal As New Label()
    Private ReadOnly lblCategory As New Label()

    Public Sub New()
        Me.Text = "Airline Ticket Billing"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Size = New Size(760, 690)
        Me.MinimumSize = New Size(700, 640)
        Me.BackColor = Color.FromArgb(247, 249, 252)
        Me.Font = New Font("Segoe UI", 9.5F)

        Dim heading As New Label With {
            .Text = "AIRLINE TICKET BILLING",
            .Dock = DockStyle.Top,
            .Height = 65,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 19.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(25, 55, 90)
        }

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .Padding = New Padding(28, 12, 28, 20),
            .AutoScroll = True
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 64.0F))

        txtPassenger.Dock = DockStyle.Fill
        cboTravelClass.Dock = DockStyle.Fill
        cboTravelClass.DropDownStyle = ComboBoxStyle.DropDownList
        cboTravelClass.Items.AddRange(New Object() {"Economy Class", "Business Class", "First Class"})
        cboTravelClass.SelectedIndex = 0
        nudPassengers.Minimum = 1
        nudPassengers.Maximum = 1000
        nudPassengers.Value = 1
        nudPassengers.Dock = DockStyle.Left
        nudPassengers.Width = 150

        AddRow(layout, "Passenger Name", txtPassenger, 42)
        AddRow(layout, "Travel Class", cboTravelClass, 42)
        AddRow(layout, "Number of Passengers", nudPassengers, 42)

        Dim services As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.TopDown,
            .Height = 105,
            .WrapContents = False
        }
        chkBaggage.Text = "Extra Baggage (100)"
        chkMeal.Text = "In-flight Meal (80)"
        chkPriority.Text = "Priority Boarding (120)"
        services.Controls.Add(chkBaggage)
        services.Controls.Add(chkMeal)
        services.Controls.Add(chkPriority)
        AddRow(layout, "Additional Services", services, 112)

        Dim calculate As New Button With {
            .Text = "CALCULATE BILL",
            .Height = 42,
            .Width = 170,
            .BackColor = Color.FromArgb(28, 92, 150),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        }
        AddHandler calculate.Click, AddressOf CalculateBill
        AddRow(layout, "Billing Action", calculate, 55)

        Dim results As New GroupBox With {
            .Text = "Billing Summary",
            .Dock = DockStyle.Fill,
            .Height = 190,
            .Padding = New Padding(12)
        }
        Dim resultLayout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 6}
        resultLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
        resultLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
        AddResultRow(resultLayout, "Ticket Charges", lblTicket)
        AddResultRow(resultLayout, "Additional Service Charges", lblServices)
        AddResultRow(resultLayout, "Subtotal", lblSubtotal)
        AddResultRow(resultLayout, "VAT (15%)", lblVat)
        AddResultRow(resultLayout, "Final Bill", lblFinal)
        lblFinal.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        AddResultRow(resultLayout, "Booking Category", lblCategory)
        lblCategory.ForeColor = Color.FromArgb(25, 110, 75)
        results.Controls.Add(resultLayout)
        AddRow(layout, "Results", results, 205)

        Dim clear As New Button With {.Text = "CLEAR", .Width = 110, .Height = 38}
        Dim close As New Button With {.Text = "CLOSE", .Width = 110, .Height = 38}
        AddHandler clear.Click, AddressOf ClearForm
        AddHandler close.Click, Sub() Me.Close()
        Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight}
        actions.Controls.Add(clear)
        actions.Controls.Add(close)
        AddRow(layout, "Other Actions", actions, 50)

        Dim card As New Panel With {.Size = New Size(680, 665)}
        card.Controls.Add(layout)
        card.Controls.Add(heading)
        CenterCard(Me, card)
    End Sub

    Private Sub AddRow(table As TableLayoutPanel, caption As String, control As Control, rowHeight As Integer)
        Dim row = table.RowCount
        table.RowCount += 1
        table.RowStyles.Add(New RowStyle(SizeType.Absolute, rowHeight))
        Dim label As New Label With {.Text = caption, .AutoSize = True, .Anchor = AnchorStyles.Left, .Padding = New Padding(0, 5, 0, 0)}
        control.Margin = New Padding(3, 5, 3, 5)
        table.Controls.Add(label, 0, row)
        table.Controls.Add(control, 1, row)
    End Sub

    Private Sub AddResultRow(table As TableLayoutPanel, caption As String, valueLabel As Label)
        Dim row = table.RowCount
        table.RowCount += 1
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 16.66F))
        valueLabel.Text = "—"
        valueLabel.AutoSize = True
        valueLabel.Anchor = AnchorStyles.Left
        table.Controls.Add(New Label With {.Text = caption, .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, row)
        table.Controls.Add(valueLabel, 1, row)
    End Sub

    Private Sub CalculateBill(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtPassenger.Text) Then
            MessageBox.Show("Please enter the passenger name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassenger.Focus()
            Return
        End If

        Dim ticketPrice As Decimal
        Select Case cboTravelClass.SelectedIndex
            Case 0 : ticketPrice = 500D
            Case 1 : ticketPrice = 900D
            Case 2 : ticketPrice = 1500D
            Case Else
                MessageBox.Show("Please select a travel class.")
                Return
        End Select

        Dim passengerCount As Decimal = nudPassengers.Value
        Dim servicePerPassenger As Decimal = 0D
        If chkBaggage.Checked Then servicePerPassenger += 100D
        If chkMeal.Checked Then servicePerPassenger += 80D
        If chkPriority.Checked Then servicePerPassenger += 120D

        ' Apply ticket and selected service rates to every passenger.
        Dim ticketCharges As Decimal = ticketPrice * passengerCount
        Dim serviceCharges As Decimal = servicePerPassenger * passengerCount
        Dim subtotal As Decimal = ticketCharges + serviceCharges
        Dim vat As Decimal = subtotal * 0.15D
        Dim finalBill As Decimal = subtotal + vat

        lblTicket.Text = ticketCharges.ToString("N2")
        lblServices.Text = serviceCharges.ToString("N2")
        lblSubtotal.Text = subtotal.ToString("N2")
        lblVat.Text = vat.ToString("N2")
        lblFinal.Text = finalBill.ToString("N2")
        lblCategory.Text = If(finalBill > 10000D, "Premium Airline Booking Category", "Standard Booking")

        If finalBill > 10000D Then
            MessageBox.Show("Premium Airline Booking Category", "Booking Category",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ClearForm(sender As Object, e As EventArgs)
        txtPassenger.Clear()
        cboTravelClass.SelectedIndex = 0
        nudPassengers.Value = 1
        chkBaggage.Checked = False
        chkMeal.Checked = False
        chkPriority.Checked = False
        For Each result As Label In New Label() {lblTicket, lblServices, lblSubtotal, lblVat, lblFinal, lblCategory}
            result.Text = "—"
        Next
        txtPassenger.Focus()
    End Sub
End Class

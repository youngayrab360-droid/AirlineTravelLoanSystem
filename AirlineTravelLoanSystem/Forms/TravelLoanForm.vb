Imports System.Drawing
Imports System.Windows.Forms
Imports System.Globalization

Public Class TravelLoanForm
    Inherits Form

    Private ReadOnly txtApplicant As New TextBox()
    Private ReadOnly txtIncome As New TextBox()
    Private ReadOnly txtYears As New TextBox()
    Private ReadOnly txtLoanAmount As New TextBox()
    Private ReadOnly btnRepayment As New Button()
    Private ReadOnly lblEligibility As New Label()
    Private ReadOnly lblMonthly As New Label()
    Private ReadOnly lblTotal As New Label()

    Public Sub New()
        Me.Text = "Travel Loan Management"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Size = New Size(720, 640)
        Me.MinimumSize = New Size(660, 590)
        Me.BackColor = Color.FromArgb(247, 249, 252)
        Me.Font = New Font("Segoe UI", 9.5F)

        Dim heading As New Label With {
            .Text = "TRAVEL LOAN MANAGEMENT",
            .Dock = DockStyle.Top,
            .Height = 65,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 19.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(25, 55, 90)
        }

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .Padding = New Padding(30, 15, 30, 20),
            .AutoScroll = True
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62.0F))

        txtApplicant.Dock = DockStyle.Fill
        txtIncome.Dock = DockStyle.Fill
        txtYears.Dock = DockStyle.Fill
        txtLoanAmount.Dock = DockStyle.Fill

        AddRow(layout, "Applicant Name", txtApplicant, 48)
        AddRow(layout, "Monthly Income", txtIncome, 48)
        AddRow(layout, "Years Employed", txtYears, 48)
        AddRow(layout, "Loan Amount Requested", txtLoanAmount, 48)

        lblEligibility.Text = "Enter applicant details to assess eligibility."
        lblEligibility.AutoSize = True
        lblEligibility.ForeColor = Color.FromArgb(75, 75, 75)
        AddRow(layout, "Eligibility Status", lblEligibility, 58)

        btnRepayment.Text = "CALCULATE REPAYMENT"
        btnRepayment.Width = 210
        btnRepayment.Height = 42
        btnRepayment.Enabled = False
        btnRepayment.BackColor = Color.FromArgb(34, 125, 105)
        btnRepayment.ForeColor = Color.White
        btnRepayment.FlatStyle = FlatStyle.Flat
        btnRepayment.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        AddHandler btnRepayment.Click, AddressOf CalculateRepayment
        AddRow(layout, "Repayment Action", btnRepayment, 58)

        Dim results As New GroupBox With {.Text = "Loan Repayment Summary", .Dock = DockStyle.Fill, .Height = 115, .Padding = New Padding(12)}
        Dim resultLayout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 2}
        resultLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
        resultLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
        AddResultRow(resultLayout, "Monthly Repayment", lblMonthly)
        AddResultRow(resultLayout, "Total Repayment (24 months)", lblTotal)
        results.Controls.Add(resultLayout)
        AddRow(layout, "Results", results, 130)

        Dim clear As New Button With {.Text = "CLEAR", .Width = 110, .Height = 38}
        Dim close As New Button With {.Text = "CLOSE", .Width = 110, .Height = 38}
        AddHandler clear.Click, AddressOf ClearForm
        AddHandler close.Click, Sub() Me.Close()
        Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill}
        actions.Controls.Add(clear)
        actions.Controls.Add(close)
        AddRow(layout, "Other Actions", actions, 50)

        ' Reassess eligibility whenever any input changes.
        AddHandler txtApplicant.TextChanged, AddressOf InputsChanged
        AddHandler txtIncome.TextChanged, AddressOf InputsChanged
        AddHandler txtYears.TextChanged, AddressOf InputsChanged
        AddHandler txtLoanAmount.TextChanged, AddressOf InputsChanged

        Dim card As New Panel With {.Size = New Size(680, 610)}
        card.Controls.Add(layout)
        card.Controls.Add(heading)
        CenterCard(Me, card)
    End Sub

    Private Sub AddRow(table As TableLayoutPanel, caption As String, control As Control, rowHeight As Integer)
        Dim row = table.RowCount
        table.RowCount += 1
        table.RowStyles.Add(New RowStyle(SizeType.Absolute, rowHeight))
        Dim label As New Label With {.Text = caption, .AutoSize = True, .Anchor = AnchorStyles.Left}
        control.Margin = New Padding(3, 6, 3, 6)
        table.Controls.Add(label, 0, row)
        table.Controls.Add(control, 1, row)
    End Sub

    Private Sub AddResultRow(table As TableLayoutPanel, caption As String, valueLabel As Label)
        Dim row = table.RowCount
        table.RowCount += 1
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        valueLabel.Text = "—"
        valueLabel.AutoSize = True
        valueLabel.Anchor = AnchorStyles.Left
        table.Controls.Add(New Label With {.Text = caption, .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, row)
        table.Controls.Add(valueLabel, 1, row)
    End Sub

    Private Function TryReadInputs(ByRef income As Decimal, ByRef years As Integer, ByRef amount As Decimal) As Boolean
        Dim incomeOk = Decimal.TryParse(txtIncome.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, income)
        Dim yearsOk = Integer.TryParse(txtYears.Text.Trim(), years)
        Dim amountOk = Decimal.TryParse(txtLoanAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, amount)
        Return incomeOk AndAlso yearsOk AndAlso amountOk
    End Function

    Private Sub InputsChanged(sender As Object, e As EventArgs)
        Dim income As Decimal = 0D
        Dim years As Integer = 0
        Dim amount As Decimal = 0D
        Dim valid = TryReadInputs(income, years, amount)

        btnRepayment.Enabled = False
        lblMonthly.Text = "—"
        lblTotal.Text = "—"

        If Not valid Then
            lblEligibility.Text = "Enter valid numeric income, employment years and loan amount."
            lblEligibility.ForeColor = Color.DimGray
            Return
        End If

        If income >= 3500D AndAlso years >= 2 Then
            If String.IsNullOrWhiteSpace(txtApplicant.Text) Then
                lblEligibility.Text = "Eligible criteria met. Enter applicant name."
                lblEligibility.ForeColor = Color.DarkOrange
            ElseIf amount <= 0D Then
                lblEligibility.Text = "Eligible criteria met. Enter a loan amount greater than zero."
                lblEligibility.ForeColor = Color.DarkOrange
            Else
                lblEligibility.Text = "Loan Application Eligible"
                lblEligibility.ForeColor = Color.FromArgb(25, 120, 75)
                btnRepayment.Enabled = True
            End If
        Else
            lblEligibility.Text = "Loan Application Rejected"
            lblEligibility.ForeColor = Color.Firebrick
            btnRepayment.Enabled = False
        End If
    End Sub

    Private Sub CalculateRepayment(sender As Object, e As EventArgs)
        Dim income As Decimal = 0D
        Dim years As Integer = 0
        Dim principal As Decimal = 0D
        If Not TryReadInputs(income, years, principal) OrElse principal <= 0D Then
            MessageBox.Show("Please enter valid loan details and a loan amount greater than zero.",
                            "Invalid Details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If income < 3500D OrElse years < 2 Then
            MessageBox.Show("Loan Application Rejected", "Eligibility",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            btnRepayment.Enabled = False
            Return
        End If

        ' Monthly amortized repayment: M = P*r*(1+r)^n / ((1+r)^n - 1).
        Dim monthlyRate As Double = 0.14R / 12.0R
        Dim months As Integer = 24
        Dim growth As Double = Math.Pow(1.0R + monthlyRate, months)
        Dim monthlyPayment As Double = CDbl(principal) * monthlyRate * growth / (growth - 1.0R)
        Dim totalPayment As Double = monthlyPayment * months

        lblMonthly.Text = monthlyPayment.ToString("N2")
        lblTotal.Text = totalPayment.ToString("N2")
    End Sub

    Private Sub ClearForm(sender As Object, e As EventArgs)
        txtApplicant.Clear()
        txtIncome.Clear()
        txtYears.Clear()
        txtLoanAmount.Clear()
        lblEligibility.Text = "Enter applicant details to assess eligibility."
        lblEligibility.ForeColor = Color.DimGray
        lblMonthly.Text = "—"
        lblTotal.Text = "—"
        btnRepayment.Enabled = False
        txtApplicant.Focus()
    End Sub
End Class

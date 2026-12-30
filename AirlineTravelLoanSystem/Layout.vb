Imports System
Imports System.Drawing
Imports System.Windows.Forms

' Keeps a fixed-size card in the middle of a form, however the window is resized.
Module LayoutHelper
    Public Sub CenterCard(form As Form, card As Control)
        Dim host As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True}
        card.BackColor = Color.White
        host.Controls.Add(card)
        AddHandler host.Layout, Sub()
                                    Dim x = Math.Max(0, (host.ClientSize.Width - card.Width) \ 2)
                                    Dim y = Math.Max(0, (host.ClientSize.Height - card.Height) \ 2)
                                    card.Location = New Point(x + host.AutoScrollPosition.X, y + host.AutoScrollPosition.Y)
                                End Sub
        form.BackColor = Color.FromArgb(226, 236, 244)
        form.Controls.Add(host)
    End Sub
End Module

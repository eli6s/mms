' SPDX-FileCopyrightText: 2025 Elias
' SPDX-License-Identifier: GPL-3.0-or-later

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class settings
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.cancel_btn = New CuoreUI.Controls.cuiButton()
        Me.save_btn = New CuoreUI.Controls.cuiButton()
        Me.MaterialDivider1 = New ReaLTaiizor.Controls.MaterialDivider()
        Me.CuiLabel2 = New CuoreUI.Controls.cuiLabel()
        Me.CuiPanel1 = New CuoreUI.Controls.cuiPanel()
        Me.change_pass_btn = New CuoreUI.Controls.cuiButton()
        Me.phone_input = New CuoreUI.Controls.cuiTextBox()
        Me.CuiLabel4 = New CuoreUI.Controls.cuiLabel()
        Me.home_addr_input = New CuoreUI.Controls.cuiTextBox()
        Me.CuiLabel3 = New CuoreUI.Controls.cuiLabel()
        Me.email_input = New CuoreUI.Controls.cuiTextBox()
        Me.CuiLabel15 = New CuoreUI.Controls.cuiLabel()
        Me.last_name_lbl = New CuoreUI.Controls.cuiLabel()
        Me.position_lbl = New CuoreUI.Controls.cuiLabel()
        Me.hire_date_lbl = New CuoreUI.Controls.cuiLabel()
        Me.dob_lbl = New CuoreUI.Controls.cuiLabel()
        Me.gender_lbl = New CuoreUI.Controls.cuiLabel()
        Me.first_name_lbl = New CuoreUI.Controls.cuiLabel()
        Me.CuiLabel10 = New CuoreUI.Controls.cuiLabel()
        Me.CuiLabel11 = New CuoreUI.Controls.cuiLabel()
        Me.CuiLabel12 = New CuoreUI.Controls.cuiLabel()
        Me.CuiLabel13 = New CuoreUI.Controls.cuiLabel()
        Me.CuiLabel14 = New CuoreUI.Controls.cuiLabel()
        Me.CuiLabel16 = New CuoreUI.Controls.cuiLabel()
        Me.salary_lbl = New CuoreUI.Controls.cuiLabel()
        Me.CuiLabel18 = New CuoreUI.Controls.cuiLabel()
        Me.username_lbl = New CuoreUI.Controls.cuiLabel()
        Me.CuiPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cancel_btn
        '
        Me.cancel_btn.CheckButton = False
        Me.cancel_btn.Checked = False
        Me.cancel_btn.CheckedBackground = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.cancel_btn.CheckedForeColor = System.Drawing.Color.White
        Me.cancel_btn.CheckedImageTint = System.Drawing.Color.White
        Me.cancel_btn.CheckedOutline = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.cancel_btn.Content = "Cancel"
        Me.cancel_btn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cancel_btn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.cancel_btn.Font = New System.Drawing.Font("Helvetica", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cancel_btn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cancel_btn.HoverBackground = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.cancel_btn.HoverForeColor = System.Drawing.Color.White
        Me.cancel_btn.HoverImageTint = System.Drawing.Color.White
        Me.cancel_btn.HoverOutline = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.cancel_btn.Image = Nothing
        Me.cancel_btn.ImageExpand = New System.Drawing.Point(3, 3)
        Me.cancel_btn.ImeMode = System.Windows.Forms.ImeMode.Close
        Me.cancel_btn.Location = New System.Drawing.Point(1590, 28)
        Me.cancel_btn.Name = "cancel_btn"
        Me.cancel_btn.NormalBackground = System.Drawing.Color.Transparent
        Me.cancel_btn.NormalForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cancel_btn.NormalImageTint = System.Drawing.Color.White
        Me.cancel_btn.NormalOutline = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.cancel_btn.OutlineThickness = 3.0!
        Me.cancel_btn.Padding = New System.Windows.Forms.Padding(12)
        Me.cancel_btn.PressedBackground = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cancel_btn.PressedForeColor = System.Drawing.Color.White
        Me.cancel_btn.PressedImageTint = System.Drawing.Color.White
        Me.cancel_btn.PressedOutline = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.cancel_btn.Rounding = New System.Windows.Forms.Padding(12)
        Me.cancel_btn.Size = New System.Drawing.Size(126, 49)
        Me.cancel_btn.TabIndex = 108
        Me.cancel_btn.TextAlignment = System.Drawing.StringAlignment.Center
        Me.cancel_btn.TextPadding = 12
        Me.cancel_btn.TextSpacing = 2
        '
        'save_btn
        '
        Me.save_btn.CheckButton = False
        Me.save_btn.Checked = False
        Me.save_btn.CheckedBackground = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.save_btn.CheckedForeColor = System.Drawing.Color.White
        Me.save_btn.CheckedImageTint = System.Drawing.Color.White
        Me.save_btn.CheckedOutline = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.save_btn.Content = "Save Changes"
        Me.save_btn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.save_btn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.save_btn.Font = New System.Drawing.Font("Helvetica", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.save_btn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.save_btn.HoverBackground = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.save_btn.HoverForeColor = System.Drawing.Color.White
        Me.save_btn.HoverImageTint = System.Drawing.Color.White
        Me.save_btn.HoverOutline = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.save_btn.Image = Nothing
        Me.save_btn.ImageExpand = New System.Drawing.Point(3, 3)
        Me.save_btn.ImeMode = System.Windows.Forms.ImeMode.Close
        Me.save_btn.Location = New System.Drawing.Point(1411, 28)
        Me.save_btn.Name = "save_btn"
        Me.save_btn.NormalBackground = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.save_btn.NormalForeColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.save_btn.NormalImageTint = System.Drawing.Color.White
        Me.save_btn.NormalOutline = System.Drawing.Color.Transparent
        Me.save_btn.OutlineThickness = 1.0!
        Me.save_btn.Padding = New System.Windows.Forms.Padding(12)
        Me.save_btn.PressedBackground = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.save_btn.PressedForeColor = System.Drawing.Color.White
        Me.save_btn.PressedImageTint = System.Drawing.Color.White
        Me.save_btn.PressedOutline = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.save_btn.Rounding = New System.Windows.Forms.Padding(12)
        Me.save_btn.Size = New System.Drawing.Size(156, 49)
        Me.save_btn.TabIndex = 10
        Me.save_btn.TextAlignment = System.Drawing.StringAlignment.Center
        Me.save_btn.TextPadding = 12
        Me.save_btn.TextSpacing = 2
        '
        'MaterialDivider1
        '
        Me.MaterialDivider1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(161, Byte), Integer))
        Me.MaterialDivider1.Depth = 0
        Me.MaterialDivider1.Location = New System.Drawing.Point(0, 92)
        Me.MaterialDivider1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER
        Me.MaterialDivider1.Name = "MaterialDivider1"
        Me.MaterialDivider1.Size = New System.Drawing.Size(1752, 1)
        Me.MaterialDivider1.TabIndex = 37
        Me.MaterialDivider1.Text = "MaterialDivider1"
        '
        'CuiLabel2
        '
        Me.CuiLabel2.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel2.Content = "Account\ Info"
        Me.CuiLabel2.Font = New System.Drawing.Font("Helvetica", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel2.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel2.Location = New System.Drawing.Point(30, 28)
        Me.CuiLabel2.Name = "CuiLabel2"
        Me.CuiLabel2.Size = New System.Drawing.Size(220, 37)
        Me.CuiLabel2.TabIndex = 86
        Me.CuiLabel2.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiPanel1
        '
        Me.CuiPanel1.BackColor = System.Drawing.Color.Transparent
        Me.CuiPanel1.Controls.Add(Me.last_name_lbl)
        Me.CuiPanel1.Controls.Add(Me.cancel_btn)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel18)
        Me.CuiPanel1.Controls.Add(Me.save_btn)
        Me.CuiPanel1.Controls.Add(Me.username_lbl)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel16)
        Me.CuiPanel1.Controls.Add(Me.salary_lbl)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel10)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel11)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel12)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel13)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel14)
        Me.CuiPanel1.Controls.Add(Me.first_name_lbl)
        Me.CuiPanel1.Controls.Add(Me.gender_lbl)
        Me.CuiPanel1.Controls.Add(Me.dob_lbl)
        Me.CuiPanel1.Controls.Add(Me.hire_date_lbl)
        Me.CuiPanel1.Controls.Add(Me.position_lbl)
        Me.CuiPanel1.Controls.Add(Me.change_pass_btn)
        Me.CuiPanel1.Controls.Add(Me.phone_input)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel4)
        Me.CuiPanel1.Controls.Add(Me.home_addr_input)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel3)
        Me.CuiPanel1.Controls.Add(Me.email_input)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel15)
        Me.CuiPanel1.Controls.Add(Me.CuiLabel2)
        Me.CuiPanel1.Controls.Add(Me.MaterialDivider1)
        Me.CuiPanel1.Location = New System.Drawing.Point(273, 145)
        Me.CuiPanel1.Margin = New System.Windows.Forms.Padding(2)
        Me.CuiPanel1.Name = "CuiPanel1"
        Me.CuiPanel1.OutlineThickness = 1.0!
        Me.CuiPanel1.PanelColor = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CuiPanel1.PanelOutlineColor = System.Drawing.Color.Transparent
        Me.CuiPanel1.Rounding = New System.Windows.Forms.Padding(8)
        Me.CuiPanel1.Size = New System.Drawing.Size(1753, 948)
        Me.CuiPanel1.TabIndex = 87
        '
        'change_pass_btn
        '
        Me.change_pass_btn.CheckButton = False
        Me.change_pass_btn.Checked = False
        Me.change_pass_btn.CheckedBackground = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.change_pass_btn.CheckedForeColor = System.Drawing.Color.White
        Me.change_pass_btn.CheckedImageTint = System.Drawing.Color.White
        Me.change_pass_btn.CheckedOutline = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.change_pass_btn.Content = "Change Password"
        Me.change_pass_btn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.change_pass_btn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.change_pass_btn.Font = New System.Drawing.Font("Helvetica", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.change_pass_btn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.change_pass_btn.HoverBackground = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.change_pass_btn.HoverForeColor = System.Drawing.Color.White
        Me.change_pass_btn.HoverImageTint = System.Drawing.Color.White
        Me.change_pass_btn.HoverOutline = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.change_pass_btn.Image = Nothing
        Me.change_pass_btn.ImageExpand = New System.Drawing.Point(3, 3)
        Me.change_pass_btn.ImeMode = System.Windows.Forms.ImeMode.Close
        Me.change_pass_btn.Location = New System.Drawing.Point(44, 845)
        Me.change_pass_btn.Name = "change_pass_btn"
        Me.change_pass_btn.NormalBackground = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.change_pass_btn.NormalForeColor = System.Drawing.Color.FromArgb(CType(CType(187, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.change_pass_btn.NormalImageTint = System.Drawing.Color.White
        Me.change_pass_btn.NormalOutline = System.Drawing.Color.Transparent
        Me.change_pass_btn.OutlineThickness = 1.0!
        Me.change_pass_btn.Padding = New System.Windows.Forms.Padding(12)
        Me.change_pass_btn.PressedBackground = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.change_pass_btn.PressedForeColor = System.Drawing.Color.White
        Me.change_pass_btn.PressedImageTint = System.Drawing.Color.White
        Me.change_pass_btn.PressedOutline = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.change_pass_btn.Rounding = New System.Windows.Forms.Padding(12)
        Me.change_pass_btn.Size = New System.Drawing.Size(206, 49)
        Me.change_pass_btn.TabIndex = 110
        Me.change_pass_btn.TextAlignment = System.Drawing.StringAlignment.Center
        Me.change_pass_btn.TextPadding = 12
        Me.change_pass_btn.TextSpacing = 2
        '
        'phone_input
        '
        Me.phone_input.BackColor = System.Drawing.Color.Transparent
        Me.phone_input.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.phone_input.Content = ""
        Me.phone_input.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.phone_input.FocusBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.phone_input.FocusImageTint = System.Drawing.Color.White
        Me.phone_input.FocusOutlineColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.phone_input.Font = New System.Drawing.Font("Helvetica", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.phone_input.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.phone_input.Image = Nothing
        Me.phone_input.ImageExpand = New System.Drawing.Point(0, 0)
        Me.phone_input.ImageOffset = New System.Drawing.Point(0, 0)
        Me.phone_input.Location = New System.Drawing.Point(43, 635)
        Me.phone_input.Margin = New System.Windows.Forms.Padding(4)
        Me.phone_input.Multiline = False
        Me.phone_input.Name = "phone_input"
        Me.phone_input.NormalImageTint = System.Drawing.Color.Silver
        Me.phone_input.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.phone_input.Padding = New System.Windows.Forms.Padding(23, 13, 23, 0)
        Me.phone_input.PasswordChar = False
        Me.phone_input.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.phone_input.PlaceholderText = "Mineral Name"
        Me.phone_input.Rounding = New System.Windows.Forms.Padding(12)
        Me.phone_input.Size = New System.Drawing.Size(335, 49)
        Me.phone_input.TabIndex = 100
        Me.phone_input.TextOffset = New System.Drawing.Size(0, 0)
        Me.phone_input.UnderlinedStyle = True
        '
        'CuiLabel4
        '
        Me.CuiLabel4.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel4.Content = "Phone\ Number"
        Me.CuiLabel4.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel4.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel4.Location = New System.Drawing.Point(19, 598)
        Me.CuiLabel4.Name = "CuiLabel4"
        Me.CuiLabel4.Size = New System.Drawing.Size(203, 30)
        Me.CuiLabel4.TabIndex = 101
        Me.CuiLabel4.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'home_addr_input
        '
        Me.home_addr_input.BackColor = System.Drawing.Color.Transparent
        Me.home_addr_input.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.home_addr_input.Content = ""
        Me.home_addr_input.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.home_addr_input.FocusBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.home_addr_input.FocusImageTint = System.Drawing.Color.White
        Me.home_addr_input.FocusOutlineColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.home_addr_input.Font = New System.Drawing.Font("Helvetica", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.home_addr_input.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.home_addr_input.Image = Nothing
        Me.home_addr_input.ImageExpand = New System.Drawing.Point(0, 0)
        Me.home_addr_input.ImageOffset = New System.Drawing.Point(0, 0)
        Me.home_addr_input.Location = New System.Drawing.Point(43, 734)
        Me.home_addr_input.Margin = New System.Windows.Forms.Padding(4)
        Me.home_addr_input.Multiline = False
        Me.home_addr_input.Name = "home_addr_input"
        Me.home_addr_input.NormalImageTint = System.Drawing.Color.Silver
        Me.home_addr_input.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.home_addr_input.Padding = New System.Windows.Forms.Padding(23, 13, 23, 0)
        Me.home_addr_input.PasswordChar = False
        Me.home_addr_input.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.home_addr_input.PlaceholderText = "Mineral Name"
        Me.home_addr_input.Rounding = New System.Windows.Forms.Padding(12)
        Me.home_addr_input.Size = New System.Drawing.Size(469, 49)
        Me.home_addr_input.TabIndex = 98
        Me.home_addr_input.TextOffset = New System.Drawing.Size(0, 0)
        Me.home_addr_input.UnderlinedStyle = True
        '
        'CuiLabel3
        '
        Me.CuiLabel3.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel3.Content = "Home\ Address"
        Me.CuiLabel3.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel3.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel3.Location = New System.Drawing.Point(19, 704)
        Me.CuiLabel3.Name = "CuiLabel3"
        Me.CuiLabel3.Size = New System.Drawing.Size(200, 30)
        Me.CuiLabel3.TabIndex = 99
        Me.CuiLabel3.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'email_input
        '
        Me.email_input.BackColor = System.Drawing.Color.Transparent
        Me.email_input.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.email_input.Content = ""
        Me.email_input.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.email_input.FocusBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.email_input.FocusImageTint = System.Drawing.Color.White
        Me.email_input.FocusOutlineColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.email_input.Font = New System.Drawing.Font("Helvetica", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.email_input.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.email_input.Image = Nothing
        Me.email_input.ImageExpand = New System.Drawing.Point(0, 0)
        Me.email_input.ImageOffset = New System.Drawing.Point(0, 0)
        Me.email_input.Location = New System.Drawing.Point(43, 529)
        Me.email_input.Margin = New System.Windows.Forms.Padding(4)
        Me.email_input.Multiline = False
        Me.email_input.Name = "email_input"
        Me.email_input.NormalImageTint = System.Drawing.Color.Silver
        Me.email_input.OutlineColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.email_input.Padding = New System.Windows.Forms.Padding(23, 13, 23, 0)
        Me.email_input.PasswordChar = False
        Me.email_input.PlaceholderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.email_input.PlaceholderText = "Mineral Name"
        Me.email_input.Rounding = New System.Windows.Forms.Padding(12)
        Me.email_input.Size = New System.Drawing.Size(335, 49)
        Me.email_input.TabIndex = 96
        Me.email_input.TextOffset = New System.Drawing.Size(0, 0)
        Me.email_input.UnderlinedStyle = True
        '
        'CuiLabel15
        '
        Me.CuiLabel15.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel15.Content = "Email\ Address"
        Me.CuiLabel15.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel15.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel15.Location = New System.Drawing.Point(19, 499)
        Me.CuiLabel15.Name = "CuiLabel15"
        Me.CuiLabel15.Size = New System.Drawing.Size(203, 30)
        Me.CuiLabel15.TabIndex = 97
        Me.CuiLabel15.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'last_name_lbl
        '
        Me.last_name_lbl.BackColor = System.Drawing.Color.Transparent
        Me.last_name_lbl.Content = "Email\ Address"
        Me.last_name_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.last_name_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.last_name_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.last_name_lbl.Location = New System.Drawing.Point(409, 133)
        Me.last_name_lbl.Name = "last_name_lbl"
        Me.last_name_lbl.Size = New System.Drawing.Size(203, 30)
        Me.last_name_lbl.TabIndex = 111
        Me.last_name_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'position_lbl
        '
        Me.position_lbl.BackColor = System.Drawing.Color.Transparent
        Me.position_lbl.Content = "Email\ Address"
        Me.position_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.position_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.position_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.position_lbl.Location = New System.Drawing.Point(253, 318)
        Me.position_lbl.Name = "position_lbl"
        Me.position_lbl.Size = New System.Drawing.Size(304, 30)
        Me.position_lbl.TabIndex = 112
        Me.position_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'hire_date_lbl
        '
        Me.hire_date_lbl.BackColor = System.Drawing.Color.Transparent
        Me.hire_date_lbl.Content = "Email\ Address"
        Me.hire_date_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.hire_date_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.hire_date_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.hire_date_lbl.Location = New System.Drawing.Point(253, 270)
        Me.hire_date_lbl.Name = "hire_date_lbl"
        Me.hire_date_lbl.Size = New System.Drawing.Size(304, 30)
        Me.hire_date_lbl.TabIndex = 113
        Me.hire_date_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'dob_lbl
        '
        Me.dob_lbl.BackColor = System.Drawing.Color.Transparent
        Me.dob_lbl.Content = "Email\ Address"
        Me.dob_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dob_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.dob_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.dob_lbl.Location = New System.Drawing.Point(253, 226)
        Me.dob_lbl.Name = "dob_lbl"
        Me.dob_lbl.Size = New System.Drawing.Size(304, 30)
        Me.dob_lbl.TabIndex = 114
        Me.dob_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'gender_lbl
        '
        Me.gender_lbl.BackColor = System.Drawing.Color.Transparent
        Me.gender_lbl.Content = "Email\ Address"
        Me.gender_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gender_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.gender_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.gender_lbl.Location = New System.Drawing.Point(253, 179)
        Me.gender_lbl.Name = "gender_lbl"
        Me.gender_lbl.Size = New System.Drawing.Size(170, 30)
        Me.gender_lbl.TabIndex = 115
        Me.gender_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'first_name_lbl
        '
        Me.first_name_lbl.BackColor = System.Drawing.Color.Transparent
        Me.first_name_lbl.Content = "Email\ Address"
        Me.first_name_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.first_name_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.first_name_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.first_name_lbl.Location = New System.Drawing.Point(253, 133)
        Me.first_name_lbl.Name = "first_name_lbl"
        Me.first_name_lbl.Size = New System.Drawing.Size(186, 30)
        Me.first_name_lbl.TabIndex = 116
        Me.first_name_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiLabel10
        '
        Me.CuiLabel10.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel10.Content = "Gender:"
        Me.CuiLabel10.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel10.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel10.Location = New System.Drawing.Point(36, 179)
        Me.CuiLabel10.Name = "CuiLabel10"
        Me.CuiLabel10.Size = New System.Drawing.Size(108, 30)
        Me.CuiLabel10.TabIndex = 122
        Me.CuiLabel10.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiLabel11
        '
        Me.CuiLabel11.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel11.Content = "Full\ Name:"
        Me.CuiLabel11.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel11.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel11.Location = New System.Drawing.Point(30, 133)
        Me.CuiLabel11.Name = "CuiLabel11"
        Me.CuiLabel11.Size = New System.Drawing.Size(152, 30)
        Me.CuiLabel11.TabIndex = 121
        Me.CuiLabel11.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiLabel12
        '
        Me.CuiLabel12.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel12.Content = "Date\ of\ Birth:"
        Me.CuiLabel12.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel12.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel12.Location = New System.Drawing.Point(36, 226)
        Me.CuiLabel12.Name = "CuiLabel12"
        Me.CuiLabel12.Size = New System.Drawing.Size(152, 30)
        Me.CuiLabel12.TabIndex = 120
        Me.CuiLabel12.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiLabel13
        '
        Me.CuiLabel13.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel13.Content = "Hire\ Date:"
        Me.CuiLabel13.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel13.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel13.Location = New System.Drawing.Point(36, 273)
        Me.CuiLabel13.Name = "CuiLabel13"
        Me.CuiLabel13.Size = New System.Drawing.Size(127, 30)
        Me.CuiLabel13.TabIndex = 119
        Me.CuiLabel13.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiLabel14
        '
        Me.CuiLabel14.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel14.Content = "Position:"
        Me.CuiLabel14.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel14.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel14.Location = New System.Drawing.Point(30, 318)
        Me.CuiLabel14.Name = "CuiLabel14"
        Me.CuiLabel14.Size = New System.Drawing.Size(127, 30)
        Me.CuiLabel14.TabIndex = 118
        Me.CuiLabel14.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiLabel16
        '
        Me.CuiLabel16.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel16.Content = "Salary:"
        Me.CuiLabel16.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel16.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel16.Location = New System.Drawing.Point(30, 363)
        Me.CuiLabel16.Name = "CuiLabel16"
        Me.CuiLabel16.Size = New System.Drawing.Size(114, 30)
        Me.CuiLabel16.TabIndex = 124
        Me.CuiLabel16.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'salary_lbl
        '
        Me.salary_lbl.BackColor = System.Drawing.Color.Transparent
        Me.salary_lbl.Content = "Email\ Address"
        Me.salary_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.salary_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.salary_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.salary_lbl.Location = New System.Drawing.Point(253, 364)
        Me.salary_lbl.Name = "salary_lbl"
        Me.salary_lbl.Size = New System.Drawing.Size(304, 30)
        Me.salary_lbl.TabIndex = 123
        Me.salary_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'CuiLabel18
        '
        Me.CuiLabel18.BackColor = System.Drawing.Color.Transparent
        Me.CuiLabel18.Content = "Username:"
        Me.CuiLabel18.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CuiLabel18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.CuiLabel18.HorizontalAlignment = System.Drawing.StringAlignment.Center
        Me.CuiLabel18.Location = New System.Drawing.Point(30, 408)
        Me.CuiLabel18.Name = "CuiLabel18"
        Me.CuiLabel18.Size = New System.Drawing.Size(146, 30)
        Me.CuiLabel18.TabIndex = 126
        Me.CuiLabel18.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'username_lbl
        '
        Me.username_lbl.BackColor = System.Drawing.Color.Transparent
        Me.username_lbl.Content = "Email\ Address"
        Me.username_lbl.Font = New System.Drawing.Font("Helvetica", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.username_lbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(84, Byte), Integer))
        Me.username_lbl.HorizontalAlignment = System.Drawing.StringAlignment.Near
        Me.username_lbl.Location = New System.Drawing.Point(253, 408)
        Me.username_lbl.Name = "username_lbl"
        Me.username_lbl.Size = New System.Drawing.Size(304, 30)
        Me.username_lbl.TabIndex = 125
        Me.username_lbl.VerticalAlignment = System.Drawing.StringAlignment.Near
        '
        'settings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.CuiPanel1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "settings"
        Me.Size = New System.Drawing.Size(2318, 1177)
        Me.CuiPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cancel_btn As CuoreUI.Controls.cuiButton
    Friend WithEvents save_btn As CuoreUI.Controls.cuiButton
    Friend WithEvents MaterialDivider1 As ReaLTaiizor.Controls.MaterialDivider
    Friend WithEvents CuiLabel2 As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiPanel1 As CuoreUI.Controls.cuiPanel
    Friend WithEvents phone_input As CuoreUI.Controls.cuiTextBox
    Friend WithEvents CuiLabel4 As CuoreUI.Controls.cuiLabel
    Friend WithEvents home_addr_input As CuoreUI.Controls.cuiTextBox
    Friend WithEvents CuiLabel3 As CuoreUI.Controls.cuiLabel
    Friend WithEvents email_input As CuoreUI.Controls.cuiTextBox
    Friend WithEvents CuiLabel15 As CuoreUI.Controls.cuiLabel
    Friend WithEvents change_pass_btn As CuoreUI.Controls.cuiButton
    Friend WithEvents first_name_lbl As CuoreUI.Controls.cuiLabel
    Friend WithEvents gender_lbl As CuoreUI.Controls.cuiLabel
    Friend WithEvents dob_lbl As CuoreUI.Controls.cuiLabel
    Friend WithEvents hire_date_lbl As CuoreUI.Controls.cuiLabel
    Friend WithEvents position_lbl As CuoreUI.Controls.cuiLabel
    Friend WithEvents last_name_lbl As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiLabel10 As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiLabel11 As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiLabel12 As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiLabel13 As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiLabel14 As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiLabel18 As CuoreUI.Controls.cuiLabel
    Friend WithEvents username_lbl As CuoreUI.Controls.cuiLabel
    Friend WithEvents CuiLabel16 As CuoreUI.Controls.cuiLabel
    Friend WithEvents salary_lbl As CuoreUI.Controls.cuiLabel
End Class

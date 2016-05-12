<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGlobalAPITest
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
    Me.ubtGlobal = New System.Windows.Forms.Button()
    Me.ubtThisIsMe = New System.Windows.Forms.Button()
    Me.btnTIMCallBack = New System.Windows.Forms.Button()
    Me.btnTIMCallbackData = New System.Windows.Forms.Button()
    Me.Button1 = New System.Windows.Forms.Button()
    Me.SuspendLayout()
    '
    'ubtGlobal
    '
    Me.ubtGlobal.Location = New System.Drawing.Point(13, 13)
    Me.ubtGlobal.Name = "ubtGlobal"
    Me.ubtGlobal.Size = New System.Drawing.Size(75, 23)
    Me.ubtGlobal.TabIndex = 0
    Me.ubtGlobal.Text = "Global"
    Me.ubtGlobal.UseVisualStyleBackColor = True
    '
    'ubtThisIsMe
    '
    Me.ubtThisIsMe.Location = New System.Drawing.Point(94, 13)
    Me.ubtThisIsMe.Name = "ubtThisIsMe"
    Me.ubtThisIsMe.Size = New System.Drawing.Size(75, 23)
    Me.ubtThisIsMe.TabIndex = 1
    Me.ubtThisIsMe.Text = "ThisIsMe"
    Me.ubtThisIsMe.UseVisualStyleBackColor = True
    '
    'btnTIMCallBack
    '
    Me.btnTIMCallBack.Location = New System.Drawing.Point(13, 73)
    Me.btnTIMCallBack.Name = "btnTIMCallBack"
    Me.btnTIMCallBack.Size = New System.Drawing.Size(108, 23)
    Me.btnTIMCallBack.TabIndex = 2
    Me.btnTIMCallBack.Text = "TIM CallBack"
    Me.btnTIMCallBack.UseVisualStyleBackColor = True
    '
    'btnTIMCallbackData
    '
    Me.btnTIMCallbackData.Location = New System.Drawing.Point(13, 116)
    Me.btnTIMCallbackData.Name = "btnTIMCallbackData"
    Me.btnTIMCallbackData.Size = New System.Drawing.Size(134, 23)
    Me.btnTIMCallbackData.TabIndex = 3
    Me.btnTIMCallbackData.Text = "TIM CallBack JSON"
    Me.btnTIMCallbackData.UseVisualStyleBackColor = True
    '
    'Button1
    '
    Me.Button1.Location = New System.Drawing.Point(46, 201)
    Me.Button1.Name = "Button1"
    Me.Button1.Size = New System.Drawing.Size(75, 23)
    Me.Button1.TabIndex = 4
    Me.Button1.Text = "Hyphen"
    Me.Button1.UseVisualStyleBackColor = True
    '
    'frmGlobalAPITest
    '
    Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
    Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
    Me.ClientSize = New System.Drawing.Size(284, 261)
    Me.Controls.Add(Me.Button1)
    Me.Controls.Add(Me.btnTIMCallbackData)
    Me.Controls.Add(Me.btnTIMCallBack)
    Me.Controls.Add(Me.ubtThisIsMe)
    Me.Controls.Add(Me.ubtGlobal)
    Me.Name = "frmGlobalAPITest"
    Me.Text = "frmGlobalAPITest"
    Me.ResumeLayout(False)

  End Sub
  Friend WithEvents ubtGlobal As System.Windows.Forms.Button
  Friend WithEvents ubtThisIsMe As System.Windows.Forms.Button
  Friend WithEvents btnTIMCallBack As System.Windows.Forms.Button
  Friend WithEvents btnTIMCallbackData As System.Windows.Forms.Button
  Friend WithEvents Button1 As System.Windows.Forms.Button
End Class

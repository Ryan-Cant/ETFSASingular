<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPasswordVerification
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
    Me.Label1 = New System.Windows.Forms.Label()
    Me.tbVerifyPassword = New System.Windows.Forms.TextBox()
    Me.btOK = New System.Windows.Forms.Button()
    Me.btCancel = New System.Windows.Forms.Button()
    Me.SuspendLayout()
    '
    'Label1
    '
    Me.Label1.AutoSize = True
    Me.Label1.Location = New System.Drawing.Point(12, 9)
    Me.Label1.Name = "Label1"
    Me.Label1.Size = New System.Drawing.Size(82, 13)
    Me.Label1.TabIndex = 0
    Me.Label1.Text = "Verify Password"
    '
    'tbVerifyPassword
    '
    Me.tbVerifyPassword.Location = New System.Drawing.Point(12, 25)
    Me.tbVerifyPassword.Name = "tbVerifyPassword"
    Me.tbVerifyPassword.Size = New System.Drawing.Size(196, 20)
    Me.tbVerifyPassword.TabIndex = 1
    '
    'btOK
    '
    Me.btOK.Location = New System.Drawing.Point(12, 51)
    Me.btOK.Name = "btOK"
    Me.btOK.Size = New System.Drawing.Size(75, 23)
    Me.btOK.TabIndex = 2
    Me.btOK.Text = "OK"
    Me.btOK.UseVisualStyleBackColor = True
    '
    'btCancel
    '
    Me.btCancel.Location = New System.Drawing.Point(133, 51)
    Me.btCancel.Name = "btCancel"
    Me.btCancel.Size = New System.Drawing.Size(75, 23)
    Me.btCancel.TabIndex = 3
    Me.btCancel.Text = "Cancel"
    Me.btCancel.UseVisualStyleBackColor = True
    '
    'frmPasswordVerification
    '
    Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
    Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
    Me.ClientSize = New System.Drawing.Size(218, 82)
    Me.Controls.Add(Me.btCancel)
    Me.Controls.Add(Me.btOK)
    Me.Controls.Add(Me.tbVerifyPassword)
    Me.Controls.Add(Me.Label1)
    Me.Name = "frmPasswordVerification"
    Me.Text = "PasswordVerification"
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub
  Friend WithEvents Label1 As System.Windows.Forms.Label
  Friend WithEvents tbVerifyPassword As System.Windows.Forms.TextBox
  Friend WithEvents btOK As System.Windows.Forms.Button
  Friend WithEvents btCancel As System.Windows.Forms.Button
End Class

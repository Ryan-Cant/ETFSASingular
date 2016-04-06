<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainMenu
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
    Me.btnUITest = New System.Windows.Forms.Button()
    Me.btnGlobalAPITest = New System.Windows.Forms.Button()
    Me.btnSchedulerTest = New System.Windows.Forms.Button()
    Me.SuspendLayout()
    '
    'btnUITest
    '
    Me.btnUITest.Dock = System.Windows.Forms.DockStyle.Top
    Me.btnUITest.Location = New System.Drawing.Point(0, 0)
    Me.btnUITest.Name = "btnUITest"
    Me.btnUITest.Size = New System.Drawing.Size(284, 40)
    Me.btnUITest.TabIndex = 0
    Me.btnUITest.Text = "UI Test"
    Me.btnUITest.UseVisualStyleBackColor = True
    '
    'btnGlobalAPITest
    '
    Me.btnGlobalAPITest.Dock = System.Windows.Forms.DockStyle.Top
    Me.btnGlobalAPITest.Location = New System.Drawing.Point(0, 40)
    Me.btnGlobalAPITest.Name = "btnGlobalAPITest"
    Me.btnGlobalAPITest.Size = New System.Drawing.Size(284, 40)
    Me.btnGlobalAPITest.TabIndex = 1
    Me.btnGlobalAPITest.Text = "Global API Test"
    Me.btnGlobalAPITest.UseVisualStyleBackColor = True
    '
    'btnSchedulerTest
    '
    Me.btnSchedulerTest.Dock = System.Windows.Forms.DockStyle.Top
    Me.btnSchedulerTest.Location = New System.Drawing.Point(0, 80)
    Me.btnSchedulerTest.Name = "btnSchedulerTest"
    Me.btnSchedulerTest.Size = New System.Drawing.Size(284, 40)
    Me.btnSchedulerTest.TabIndex = 2
    Me.btnSchedulerTest.Text = "Scheduler Test"
    Me.btnSchedulerTest.UseVisualStyleBackColor = True
    '
    'frmMainMenu
    '
    Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
    Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
    Me.ClientSize = New System.Drawing.Size(284, 261)
    Me.Controls.Add(Me.btnSchedulerTest)
    Me.Controls.Add(Me.btnGlobalAPITest)
    Me.Controls.Add(Me.btnUITest)
    Me.Name = "frmMainMenu"
    Me.Text = "Main Menu"
    Me.ResumeLayout(False)

  End Sub
  Friend WithEvents btnUITest As System.Windows.Forms.Button
  Friend WithEvents btnGlobalAPITest As System.Windows.Forms.Button
  Friend WithEvents btnSchedulerTest As System.Windows.Forms.Button
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDoBills
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDoBills))
        Me.btnAdvance = New System.Windows.Forms.Label()
        Me.ToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnSave = New System.Windows.Forms.Label()
        Me.btnDelete = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnMinimize = New System.Windows.Forms.Button()
        Me.btnMilitaryNo = New System.Windows.Forms.Button()
        Me.btnMilitaryYes = New System.Windows.Forms.Button()
        Me.btnUpgradeNo = New System.Windows.Forms.Button()
        Me.btnUpgradYes = New System.Windows.Forms.Button()
        Me.btnChangeDB = New System.Windows.Forms.Button()
        Me.dgvBills = New System.Windows.Forms.DataGridView()
        Me.picIcon = New System.Windows.Forms.PictureBox()
        Me.dgvFunds = New System.Windows.Forms.DataGridView()
        Me.flyCalendar = New System.Windows.Forms.FlowLayoutPanel()
        Me.MonthCalendar = New System.Windows.Forms.MonthCalendar()
        Me.tipAbout = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnlTitlebar = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblDoBills = New System.Windows.Forms.Label()
        Me.pnlAdvance = New System.Windows.Forms.Panel()
        Me.txtAdvance = New System.Windows.Forms.TextBox()
        Me.btnCommit = New System.Windows.Forms.Label()
        Me.grpMorD = New System.Windows.Forms.GroupBox()
        Me.radYears = New System.Windows.Forms.RadioButton()
        Me.radDays = New System.Windows.Forms.RadioButton()
        Me.radMonths = New System.Windows.Forms.RadioButton()
        Me.lblAdvance = New System.Windows.Forms.Label()
        Me.pnlDelete = New System.Windows.Forms.Panel()
        Me.btnDelNo = New System.Windows.Forms.Button()
        Me.btnDelYes = New System.Windows.Forms.Button()
        Me.lblDeleteMsg = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblDeleteTitle = New System.Windows.Forms.Label()
        Me.pnlMilitary = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblMilitaryPerks = New System.Windows.Forms.Label()
        Me.pnlUpgrade = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.mnuSettings = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuDataLocation = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBackupLoction = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRunBackup = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlAbout = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.btnFreeby = New System.Windows.Forms.Button()
        Me.lblAbout = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblUnlock = New System.Windows.Forms.Label()
        Me.pnlExpiryWarning = New System.Windows.Forms.Panel()
        Me.lblExpiryMessage = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.utblAnalysis = New DoBills.UsageTableLayoutPanel()
        Me.lblRecordUsage = New System.Windows.Forms.Label()
        Me.lblRemainder = New System.Windows.Forms.Label()
        Me.lblTotalFunds = New System.Windows.Forms.Label()
        Me.lblTotalBills = New System.Windows.Forms.Label()
        Me.lblRecordsAllowed = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblMilitary = New System.Windows.Forms.Label()
        Me.tabBills = New DoBills.TabButton()
        Me.tabFunds = New DoBills.TabButton()
        Me.btnClear = New DoBills.TabButton()
        Me.btnCalendar = New DoBills.TabButton()
        CType(Me.dgvBills, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picIcon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvFunds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flyCalendar.SuspendLayout()
        Me.pnlTitlebar.SuspendLayout()
        Me.pnlAdvance.SuspendLayout()
        Me.grpMorD.SuspendLayout()
        Me.pnlDelete.SuspendLayout()
        Me.pnlMilitary.SuspendLayout()
        Me.pnlUpgrade.SuspendLayout()
        Me.mnuSettings.SuspendLayout()
        Me.pnlAbout.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlExpiryWarning.SuspendLayout()
        Me.utblAnalysis.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAdvance
        '
        Me.btnAdvance.AutoSize = True
        Me.btnAdvance.BackColor = System.Drawing.Color.DimGray
        Me.btnAdvance.Font = New System.Drawing.Font("Wingdings", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.btnAdvance.ForeColor = System.Drawing.Color.White
        Me.btnAdvance.Location = New System.Drawing.Point(443, 48)
        Me.btnAdvance.Name = "btnAdvance"
        Me.btnAdvance.Size = New System.Drawing.Size(24, 17)
        Me.btnAdvance.TabIndex = 1
        Me.btnAdvance.Tag = "300"
        Me.btnAdvance.Text = "à"
        Me.btnAdvance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip.SetToolTip(Me.btnAdvance, "Advance record.")
        '
        'ToolTip
        '
        Me.ToolTip.BackColor = System.Drawing.Color.LavenderBlush
        Me.ToolTip.ForeColor = System.Drawing.Color.Black
        '
        'btnSave
        '
        Me.btnSave.AutoSize = True
        Me.btnSave.BackColor = System.Drawing.Color.DimGray
        Me.btnSave.Font = New System.Drawing.Font("Wingdings", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(493, 45)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(30, 23)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Tag = "302"
        Me.btnSave.Text = "<"
        Me.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip.SetToolTip(Me.btnSave, "Save changes.")
        '
        'btnDelete
        '
        Me.btnDelete.AutoSize = True
        Me.btnDelete.BackColor = System.Drawing.Color.DimGray
        Me.btnDelete.Font = New System.Drawing.Font("Segoe MDL2 Assets", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(468, 48)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(24, 16)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Tag = "301"
        Me.btnDelete.Text = ""
        Me.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip.SetToolTip(Me.btnDelete, "Delete record.")
        '
        'btnClose
        '
        Me.btnClose.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Segoe MDL2 Assets", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(516, 0)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(29, 29)
        Me.btnClose.TabIndex = 99
        Me.btnClose.Tag = "999"
        Me.btnClose.Text = ""
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ToolTip.SetToolTip(Me.btnClose, "Close")
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnMinimize
        '
        Me.btnMinimize.FlatAppearance.BorderSize = 0
        Me.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray
        Me.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMinimize.Font = New System.Drawing.Font("Segoe MDL2 Assets", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinimize.ForeColor = System.Drawing.Color.White
        Me.btnMinimize.Location = New System.Drawing.Point(487, 0)
        Me.btnMinimize.Margin = New System.Windows.Forms.Padding(0, 3, 3, 3)
        Me.btnMinimize.Name = "btnMinimize"
        Me.btnMinimize.Size = New System.Drawing.Size(30, 29)
        Me.btnMinimize.TabIndex = 100
        Me.btnMinimize.Tag = "998"
        Me.btnMinimize.Text = "―"
        Me.ToolTip.SetToolTip(Me.btnMinimize, "Minimize")
        Me.btnMinimize.UseVisualStyleBackColor = True
        '
        'btnMilitaryNo
        '
        Me.btnMilitaryNo.BackColor = System.Drawing.Color.DimGray
        Me.btnMilitaryNo.FlatAppearance.BorderSize = 0
        Me.btnMilitaryNo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray
        Me.btnMilitaryNo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver
        Me.btnMilitaryNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMilitaryNo.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMilitaryNo.ForeColor = System.Drawing.Color.White
        Me.btnMilitaryNo.Location = New System.Drawing.Point(137, 193)
        Me.btnMilitaryNo.Name = "btnMilitaryNo"
        Me.btnMilitaryNo.Size = New System.Drawing.Size(136, 34)
        Me.btnMilitaryNo.TabIndex = 4
        Me.btnMilitaryNo.Tag = "602"
        Me.btnMilitaryNo.Text = "No"
        Me.ToolTip.SetToolTip(Me.btnMilitaryNo, "No, just browsing.")
        Me.btnMilitaryNo.UseVisualStyleBackColor = False
        '
        'btnMilitaryYes
        '
        Me.btnMilitaryYes.BackColor = System.Drawing.Color.DimGray
        Me.btnMilitaryYes.FlatAppearance.BorderSize = 0
        Me.btnMilitaryYes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnMilitaryYes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.btnMilitaryYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMilitaryYes.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMilitaryYes.ForeColor = System.Drawing.Color.White
        Me.btnMilitaryYes.Location = New System.Drawing.Point(0, 193)
        Me.btnMilitaryYes.Name = "btnMilitaryYes"
        Me.btnMilitaryYes.Size = New System.Drawing.Size(136, 34)
        Me.btnMilitaryYes.TabIndex = 3
        Me.btnMilitaryYes.Tag = "601"
        Me.btnMilitaryYes.Text = "Yes"
        Me.ToolTip.SetToolTip(Me.btnMilitaryYes, "Yes, that's me.")
        Me.btnMilitaryYes.UseVisualStyleBackColor = False
        '
        'btnUpgradeNo
        '
        Me.btnUpgradeNo.BackColor = System.Drawing.Color.DimGray
        Me.btnUpgradeNo.FlatAppearance.BorderSize = 0
        Me.btnUpgradeNo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray
        Me.btnUpgradeNo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver
        Me.btnUpgradeNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpgradeNo.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpgradeNo.ForeColor = System.Drawing.Color.White
        Me.btnUpgradeNo.Location = New System.Drawing.Point(161, 132)
        Me.btnUpgradeNo.Name = "btnUpgradeNo"
        Me.btnUpgradeNo.Size = New System.Drawing.Size(161, 34)
        Me.btnUpgradeNo.TabIndex = 4
        Me.btnUpgradeNo.Tag = "702"
        Me.btnUpgradeNo.Text = "No"
        Me.ToolTip.SetToolTip(Me.btnUpgradeNo, "No, not yet.")
        Me.btnUpgradeNo.UseVisualStyleBackColor = False
        '
        'btnUpgradYes
        '
        Me.btnUpgradYes.BackColor = System.Drawing.Color.DimGray
        Me.btnUpgradYes.FlatAppearance.BorderSize = 0
        Me.btnUpgradYes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnUpgradYes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.btnUpgradYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpgradYes.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpgradYes.ForeColor = System.Drawing.Color.White
        Me.btnUpgradYes.Location = New System.Drawing.Point(0, 132)
        Me.btnUpgradYes.Name = "btnUpgradYes"
        Me.btnUpgradYes.Size = New System.Drawing.Size(160, 34)
        Me.btnUpgradYes.TabIndex = 3
        Me.btnUpgradYes.Tag = "701"
        Me.btnUpgradYes.Text = "Yes"
        Me.ToolTip.SetToolTip(Me.btnUpgradYes, "Yes, upgrade me.")
        Me.btnUpgradYes.UseVisualStyleBackColor = False
        '
        'btnChangeDB
        '
        Me.btnChangeDB.FlatAppearance.BorderSize = 0
        Me.btnChangeDB.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray
        Me.btnChangeDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChangeDB.Font = New System.Drawing.Font("Segoe MDL2 Assets", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeDB.ForeColor = System.Drawing.Color.White
        Me.btnChangeDB.Location = New System.Drawing.Point(459, 0)
        Me.btnChangeDB.Name = "btnChangeDB"
        Me.btnChangeDB.Size = New System.Drawing.Size(30, 29)
        Me.btnChangeDB.TabIndex = 103
        Me.btnChangeDB.Tag = "997"
        Me.btnChangeDB.Text = ""
        Me.ToolTip.SetToolTip(Me.btnChangeDB, "Select database file.")
        Me.btnChangeDB.UseVisualStyleBackColor = True
        '
        'dgvBills
        '
        Me.dgvBills.AllowUserToResizeColumns = False
        Me.dgvBills.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.NavajoWhite
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        Me.dgvBills.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvBills.BackgroundColor = System.Drawing.Color.LightSteelBlue
        Me.dgvBills.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvBills.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.NavajoWhite
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvBills.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvBills.ColumnHeadersHeight = 25
        Me.dgvBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.NavajoWhite
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvBills.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvBills.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgvBills.EnableHeadersVisualStyles = False
        Me.dgvBills.GridColor = System.Drawing.Color.LightSteelBlue
        Me.dgvBills.Location = New System.Drawing.Point(13, 70)
        Me.dgvBills.MultiSelect = False
        Me.dgvBills.Name = "dgvBills"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.NavajoWhite
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvBills.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvBills.RowHeadersWidth = 12
        Me.dgvBills.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvBills.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvBills.Size = New System.Drawing.Size(518, 245)
        Me.dgvBills.TabIndex = 29
        Me.dgvBills.Tag = "Bills"
        Me.dgvBills.Visible = False
        '
        'picIcon
        '
        Me.picIcon.Image = Global.DoBills.My.Resources.Resources.SmallTile_scale_100
        Me.picIcon.ImageLocation = ""
        Me.picIcon.InitialImage = Global.DoBills.My.Resources.Resources.SmallTile_scale_100
        Me.picIcon.Location = New System.Drawing.Point(6, 0)
        Me.picIcon.Name = "picIcon"
        Me.picIcon.Size = New System.Drawing.Size(32, 29)
        Me.picIcon.TabIndex = 102
        Me.picIcon.TabStop = False
        '
        'dgvFunds
        '
        Me.dgvFunds.AllowUserToResizeColumns = False
        Me.dgvFunds.AllowUserToResizeRows = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.NavajoWhite
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black
        Me.dgvFunds.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvFunds.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.dgvFunds.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvFunds.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.NavajoWhite
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvFunds.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvFunds.ColumnHeadersHeight = 25
        Me.dgvFunds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.NavajoWhite
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvFunds.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgvFunds.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgvFunds.EnableHeadersVisualStyles = False
        Me.dgvFunds.GridColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.dgvFunds.Location = New System.Drawing.Point(13, 70)
        Me.dgvFunds.MultiSelect = False
        Me.dgvFunds.Name = "dgvFunds"
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(190, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.DarkSalmon
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvFunds.RowHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgvFunds.RowHeadersWidth = 12
        Me.dgvFunds.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgvFunds.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvFunds.ShowRowErrors = False
        Me.dgvFunds.Size = New System.Drawing.Size(518, 245)
        Me.dgvFunds.TabIndex = 30
        Me.dgvFunds.Tag = "2"
        Me.dgvFunds.Visible = False
        '
        'flyCalendar
        '
        Me.flyCalendar.BackColor = System.Drawing.Color.DimGray
        Me.flyCalendar.Controls.Add(Me.MonthCalendar)
        Me.flyCalendar.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flyCalendar.Location = New System.Drawing.Point(150, 70)
        Me.flyCalendar.Name = "flyCalendar"
        Me.flyCalendar.Size = New System.Drawing.Size(244, 181)
        Me.flyCalendar.TabIndex = 75
        Me.flyCalendar.Visible = False
        '
        'MonthCalendar
        '
        Me.MonthCalendar.BackColor = System.Drawing.Color.Beige
        Me.MonthCalendar.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MonthCalendar.Location = New System.Drawing.Point(9, 9)
        Me.MonthCalendar.Name = "MonthCalendar"
        Me.MonthCalendar.ShowToday = False
        Me.MonthCalendar.TabIndex = 74
        Me.MonthCalendar.TodayDate = New Date(2025, 1, 21, 0, 0, 0, 0)
        Me.MonthCalendar.TrailingForeColor = System.Drawing.Color.IndianRed
        '
        'tipAbout
        '
        Me.tipAbout.IsBalloon = True
        Me.tipAbout.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.tipAbout.ToolTipTitle = "DoBills 2026"
        '
        'pnlTitlebar
        '
        Me.pnlTitlebar.Controls.Add(Me.Label13)
        Me.pnlTitlebar.Controls.Add(Me.lblTitle)
        Me.pnlTitlebar.Controls.Add(Me.btnChangeDB)
        Me.pnlTitlebar.Controls.Add(Me.picIcon)
        Me.pnlTitlebar.Controls.Add(Me.btnMinimize)
        Me.pnlTitlebar.Controls.Add(Me.btnClose)
        Me.pnlTitlebar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTitlebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlTitlebar.Name = "pnlTitlebar"
        Me.pnlTitlebar.Size = New System.Drawing.Size(545, 29)
        Me.pnlTitlebar.TabIndex = 98
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(43, 5)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(55, 19)
        Me.Label13.TabIndex = 105
        Me.Label13.Text = "DoBills"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(100, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(47, 15)
        Me.lblTitle.TabIndex = 104
        Me.lblTitle.Text = "DoBills"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblDoBills
        '
        Me.lblDoBills.BackColor = System.Drawing.Color.DimGray
        Me.lblDoBills.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDoBills.ForeColor = System.Drawing.Color.White
        Me.lblDoBills.Location = New System.Drawing.Point(13, 321)
        Me.lblDoBills.Name = "lblDoBills"
        Me.lblDoBills.Size = New System.Drawing.Size(518, 15)
        Me.lblDoBills.TabIndex = 101
        Me.lblDoBills.Text = "DoBills"
        Me.lblDoBills.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlAdvance
        '
        Me.pnlAdvance.Controls.Add(Me.txtAdvance)
        Me.pnlAdvance.Controls.Add(Me.btnCommit)
        Me.pnlAdvance.Controls.Add(Me.grpMorD)
        Me.pnlAdvance.Controls.Add(Me.lblAdvance)
        Me.pnlAdvance.Location = New System.Drawing.Point(120, 70)
        Me.pnlAdvance.Name = "pnlAdvance"
        Me.pnlAdvance.Size = New System.Drawing.Size(308, 80)
        Me.pnlAdvance.TabIndex = 100
        Me.pnlAdvance.Visible = False
        '
        'txtAdvance
        '
        Me.txtAdvance.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.18868!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAdvance.Location = New System.Drawing.Point(12, 40)
        Me.txtAdvance.Margin = New System.Windows.Forms.Padding(12)
        Me.txtAdvance.Name = "txtAdvance"
        Me.txtAdvance.Size = New System.Drawing.Size(32, 23)
        Me.txtAdvance.TabIndex = 14
        Me.txtAdvance.Text = "1"
        Me.txtAdvance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtAdvance.WordWrap = False
        '
        'btnCommit
        '
        Me.btnCommit.AutoSize = True
        Me.btnCommit.BackColor = System.Drawing.Color.Transparent
        Me.btnCommit.Font = New System.Drawing.Font("Wingdings", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.btnCommit.ForeColor = System.Drawing.Color.White
        Me.btnCommit.Location = New System.Drawing.Point(266, 38)
        Me.btnCommit.Margin = New System.Windows.Forms.Padding(12, 12, 3, 12)
        Me.btnCommit.Name = "btnCommit"
        Me.btnCommit.Size = New System.Drawing.Size(37, 32)
        Me.btnCommit.TabIndex = 16
        Me.btnCommit.Tag = "400"
        Me.btnCommit.Text = "ü"
        '
        'grpMorD
        '
        Me.grpMorD.BackColor = System.Drawing.Color.Transparent
        Me.grpMorD.Controls.Add(Me.radYears)
        Me.grpMorD.Controls.Add(Me.radDays)
        Me.grpMorD.Controls.Add(Me.radMonths)
        Me.grpMorD.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.grpMorD.Location = New System.Drawing.Point(56, 29)
        Me.grpMorD.Name = "grpMorD"
        Me.grpMorD.Size = New System.Drawing.Size(205, 40)
        Me.grpMorD.TabIndex = 15
        Me.grpMorD.TabStop = False
        '
        'radYears
        '
        Me.radYears.AutoSize = True
        Me.radYears.ForeColor = System.Drawing.Color.White
        Me.radYears.Location = New System.Drawing.Point(141, 14)
        Me.radYears.Name = "radYears"
        Me.radYears.Size = New System.Drawing.Size(52, 17)
        Me.radYears.TabIndex = 2
        Me.radYears.Text = "Years"
        Me.radYears.UseVisualStyleBackColor = True
        '
        'radDays
        '
        Me.radDays.AutoSize = True
        Me.radDays.ForeColor = System.Drawing.Color.White
        Me.radDays.Location = New System.Drawing.Point(83, 14)
        Me.radDays.Name = "radDays"
        Me.radDays.Size = New System.Drawing.Size(49, 17)
        Me.radDays.TabIndex = 1
        Me.radDays.Text = "Days"
        Me.radDays.UseVisualStyleBackColor = True
        '
        'radMonths
        '
        Me.radMonths.AutoSize = True
        Me.radMonths.Checked = True
        Me.radMonths.ForeColor = System.Drawing.Color.White
        Me.radMonths.Location = New System.Drawing.Point(13, 14)
        Me.radMonths.Name = "radMonths"
        Me.radMonths.Size = New System.Drawing.Size(60, 17)
        Me.radMonths.TabIndex = 0
        Me.radMonths.TabStop = True
        Me.radMonths.Text = "Months"
        Me.radMonths.UseVisualStyleBackColor = True
        '
        'lblAdvance
        '
        Me.lblAdvance.BackColor = System.Drawing.Color.Gainsboro
        Me.lblAdvance.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblAdvance.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAdvance.ForeColor = System.Drawing.Color.Black
        Me.lblAdvance.Location = New System.Drawing.Point(0, 0)
        Me.lblAdvance.Name = "lblAdvance"
        Me.lblAdvance.Size = New System.Drawing.Size(308, 23)
        Me.lblAdvance.TabIndex = 17
        Me.lblAdvance.Text = "Advance"
        Me.lblAdvance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlDelete
        '
        Me.pnlDelete.Controls.Add(Me.btnDelNo)
        Me.pnlDelete.Controls.Add(Me.btnDelYes)
        Me.pnlDelete.Controls.Add(Me.lblDeleteMsg)
        Me.pnlDelete.Controls.Add(Me.Label1)
        Me.pnlDelete.Controls.Add(Me.lblDeleteTitle)
        Me.pnlDelete.Location = New System.Drawing.Point(156, 100)
        Me.pnlDelete.Name = "pnlDelete"
        Me.pnlDelete.Size = New System.Drawing.Size(234, 206)
        Me.pnlDelete.TabIndex = 101
        Me.pnlDelete.Visible = False
        '
        'btnDelNo
        '
        Me.btnDelNo.BackColor = System.Drawing.Color.DimGray
        Me.btnDelNo.FlatAppearance.BorderSize = 0
        Me.btnDelNo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray
        Me.btnDelNo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver
        Me.btnDelNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelNo.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelNo.ForeColor = System.Drawing.Color.White
        Me.btnDelNo.Location = New System.Drawing.Point(117, 172)
        Me.btnDelNo.Name = "btnDelNo"
        Me.btnDelNo.Size = New System.Drawing.Size(117, 34)
        Me.btnDelNo.TabIndex = 4
        Me.btnDelNo.Tag = "501"
        Me.btnDelNo.Text = "No"
        Me.btnDelNo.UseVisualStyleBackColor = False
        '
        'btnDelYes
        '
        Me.btnDelYes.BackColor = System.Drawing.Color.DimGray
        Me.btnDelYes.FlatAppearance.BorderSize = 0
        Me.btnDelYes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnDelYes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.btnDelYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelYes.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelYes.ForeColor = System.Drawing.Color.White
        Me.btnDelYes.Location = New System.Drawing.Point(0, 172)
        Me.btnDelYes.Name = "btnDelYes"
        Me.btnDelYes.Size = New System.Drawing.Size(117, 34)
        Me.btnDelYes.TabIndex = 3
        Me.btnDelYes.Tag = "500"
        Me.btnDelYes.Text = "Yes"
        Me.btnDelYes.UseVisualStyleBackColor = False
        '
        'lblDeleteMsg
        '
        Me.lblDeleteMsg.AutoSize = True
        Me.lblDeleteMsg.BackColor = System.Drawing.Color.DimGray
        Me.lblDeleteMsg.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeleteMsg.ForeColor = System.Drawing.Color.White
        Me.lblDeleteMsg.Location = New System.Drawing.Point(59, 41)
        Me.lblDeleteMsg.MaximumSize = New System.Drawing.Size(160, 0)
        Me.lblDeleteMsg.Name = "lblDeleteMsg"
        Me.lblDeleteMsg.Size = New System.Drawing.Size(68, 19)
        Me.lblDeleteMsg.TabIndex = 2
        Me.lblDeleteMsg.Text = "Message"
        Me.lblDeleteMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe MDL2 Assets", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(6, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.Label1.Size = New System.Drawing.Size(56, 32)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = ""
        '
        'lblDeleteTitle
        '
        Me.lblDeleteTitle.BackColor = System.Drawing.Color.Gainsboro
        Me.lblDeleteTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblDeleteTitle.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDeleteTitle.ForeColor = System.Drawing.Color.Black
        Me.lblDeleteTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblDeleteTitle.Name = "lblDeleteTitle"
        Me.lblDeleteTitle.Size = New System.Drawing.Size(234, 29)
        Me.lblDeleteTitle.TabIndex = 0
        Me.lblDeleteTitle.Text = "Delete"
        Me.lblDeleteTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlMilitary
        '
        Me.pnlMilitary.Controls.Add(Me.btnMilitaryNo)
        Me.pnlMilitary.Controls.Add(Me.btnMilitaryYes)
        Me.pnlMilitary.Controls.Add(Me.Label5)
        Me.pnlMilitary.Controls.Add(Me.Label6)
        Me.pnlMilitary.Controls.Add(Me.lblMilitaryPerks)
        Me.pnlMilitary.Location = New System.Drawing.Point(136, 77)
        Me.pnlMilitary.Name = "pnlMilitary"
        Me.pnlMilitary.Size = New System.Drawing.Size(274, 227)
        Me.pnlMilitary.TabIndex = 104
        Me.pnlMilitary.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.DimGray
        Me.Label5.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(59, 41)
        Me.Label5.MaximumSize = New System.Drawing.Size(200, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(200, 133)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "If you are active duty, veteran, or first responder, I’d like to quietly lift som" &
    "e limits in this app as a thank you. " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "This is honor‑based — no proof is reque" &
    "sted or stored."
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe MDL2 Assets", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Gold
        Me.Label6.Location = New System.Drawing.Point(6, 41)
        Me.Label6.Name = "Label6"
        Me.Label6.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.Label6.Size = New System.Drawing.Size(56, 32)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = ""
        '
        'lblMilitaryPerks
        '
        Me.lblMilitaryPerks.BackColor = System.Drawing.Color.Gainsboro
        Me.lblMilitaryPerks.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblMilitaryPerks.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMilitaryPerks.ForeColor = System.Drawing.Color.Black
        Me.lblMilitaryPerks.Location = New System.Drawing.Point(0, 0)
        Me.lblMilitaryPerks.Name = "lblMilitaryPerks"
        Me.lblMilitaryPerks.Size = New System.Drawing.Size(274, 29)
        Me.lblMilitaryPerks.TabIndex = 0
        Me.lblMilitaryPerks.Text = "Military Appreciation"
        Me.lblMilitaryPerks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlUpgrade
        '
        Me.pnlUpgrade.Controls.Add(Me.Label10)
        Me.pnlUpgrade.Controls.Add(Me.btnUpgradeNo)
        Me.pnlUpgrade.Controls.Add(Me.btnUpgradYes)
        Me.pnlUpgrade.Controls.Add(Me.Label7)
        Me.pnlUpgrade.Controls.Add(Me.Label9)
        Me.pnlUpgrade.Controls.Add(Me.Label8)
        Me.pnlUpgrade.Location = New System.Drawing.Point(112, 77)
        Me.pnlUpgrade.Name = "pnlUpgrade"
        Me.pnlUpgrade.Size = New System.Drawing.Size(322, 166)
        Me.pnlUpgrade.TabIndex = 107
        Me.pnlUpgrade.Visible = False
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.Color.DimGray
        Me.Label10.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(62, 29)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(249, 101)
        Me.Label10.TabIndex = 5
        Me.Label10.Text = "Annual upgrade to unlimited records." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Standard: $14.99" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Military / First Respon" &
    "der: $12.99"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.Color.DimGray
        Me.Label7.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(54, 41)
        Me.Label7.Margin = New System.Windows.Forms.Padding(0)
        Me.Label7.MaximumSize = New System.Drawing.Size(160, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(160, 0)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "Annual upgrade to unlimited records." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Standard: $14.99" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Military/First Responde" &
    "r: $12.99"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label9
        '
        Me.Label9.BackColor = System.Drawing.Color.Gainsboro
        Me.Label9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label9.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(0, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(322, 29)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Upgrade"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe MDL2 Assets", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.LimeGreen
        Me.Label8.Location = New System.Drawing.Point(-7, 7)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 64)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "∞"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'mnuSettings
        '
        Me.mnuSettings.BackColor = System.Drawing.Color.Gray
        Me.mnuSettings.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mnuSettings.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuDataLocation, Me.mnuBackupLoction, Me.mnuRunBackup})
        Me.mnuSettings.Name = "mnuSettings"
        Me.mnuSettings.ShowImageMargin = False
        Me.mnuSettings.Size = New System.Drawing.Size(192, 76)
        '
        'mnuDataLocation
        '
        Me.mnuDataLocation.ForeColor = System.Drawing.Color.White
        Me.mnuDataLocation.Name = "mnuDataLocation"
        Me.mnuDataLocation.Size = New System.Drawing.Size(191, 24)
        Me.mnuDataLocation.Tag = "1001"
        Me.mnuDataLocation.Text = "Change data location"
        '
        'mnuBackupLoction
        '
        Me.mnuBackupLoction.ForeColor = System.Drawing.Color.White
        Me.mnuBackupLoction.Name = "mnuBackupLoction"
        Me.mnuBackupLoction.Size = New System.Drawing.Size(191, 24)
        Me.mnuBackupLoction.Tag = "1002"
        Me.mnuBackupLoction.Text = "Set backup location"
        Me.mnuBackupLoction.ToolTipText = "Must differ from the datafile path"
        '
        'mnuRunBackup
        '
        Me.mnuRunBackup.Enabled = False
        Me.mnuRunBackup.ForeColor = System.Drawing.Color.White
        Me.mnuRunBackup.Name = "mnuRunBackup"
        Me.mnuRunBackup.Size = New System.Drawing.Size(191, 24)
        Me.mnuRunBackup.Tag = "1003"
        Me.mnuRunBackup.Text = "Run backup now"
        Me.mnuRunBackup.ToolTipText = "Backup location must be set first."
        '
        'pnlAbout
        '
        Me.pnlAbout.Controls.Add(Me.Label12)
        Me.pnlAbout.Controls.Add(Me.btnFreeby)
        Me.pnlAbout.Controls.Add(Me.lblAbout)
        Me.pnlAbout.Controls.Add(Me.PictureBox1)
        Me.pnlAbout.Location = New System.Drawing.Point(20, 30)
        Me.pnlAbout.Name = "pnlAbout"
        Me.pnlAbout.Size = New System.Drawing.Size(504, 237)
        Me.pnlAbout.TabIndex = 108
        Me.pnlAbout.Visible = False
        '
        'Label12
        '
        Me.Label12.BackColor = System.Drawing.Color.Gainsboro
        Me.Label12.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label12.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(0, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(504, 29)
        Me.Label12.TabIndex = 106
        Me.Label12.Text = "DoBills 2026"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnFreeby
        '
        Me.btnFreeby.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnFreeby.FlatAppearance.BorderSize = 0
        Me.btnFreeby.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnFreeby.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.btnFreeby.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFreeby.ForeColor = System.Drawing.Color.White
        Me.btnFreeby.Location = New System.Drawing.Point(0, 202)
        Me.btnFreeby.Name = "btnFreeby"
        Me.btnFreeby.Size = New System.Drawing.Size(504, 35)
        Me.btnFreeby.TabIndex = 105
        Me.btnFreeby.Tag = "703"
        Me.btnFreeby.Text = "Thanks!"
        Me.btnFreeby.UseVisualStyleBackColor = True
        '
        'lblAbout
        '
        Me.lblAbout.AutoSize = True
        Me.lblAbout.ForeColor = System.Drawing.Color.White
        Me.lblAbout.Location = New System.Drawing.Point(70, 44)
        Me.lblAbout.Name = "lblAbout"
        Me.lblAbout.Size = New System.Drawing.Size(35, 13)
        Me.lblAbout.TabIndex = 104
        Me.lblAbout.Text = "About"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.DoBills.My.Resources.Resources.SmallTile_scale_100
        Me.PictureBox1.ImageLocation = ""
        Me.PictureBox1.InitialImage = Global.DoBills.My.Resources.Resources.SmallTile_scale_100
        Me.PictureBox1.Location = New System.Drawing.Point(16, 38)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(32, 29)
        Me.PictureBox1.TabIndex = 103
        Me.PictureBox1.TabStop = False
        '
        'lblUnlock
        '
        Me.lblUnlock.AutoSize = True
        Me.lblUnlock.Font = New System.Drawing.Font("Segoe MDL2 Assets", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUnlock.ForeColor = System.Drawing.Color.DimGray
        Me.lblUnlock.Location = New System.Drawing.Point(0, 400)
        Me.lblUnlock.Name = "lblUnlock"
        Me.lblUnlock.Size = New System.Drawing.Size(16, 11)
        Me.lblUnlock.TabIndex = 109
        Me.lblUnlock.Tag = "777"
        Me.lblUnlock.Text = ""
        '
        'pnlExpiryWarning
        '
        Me.pnlExpiryWarning.Controls.Add(Me.lblExpiryMessage)
        Me.pnlExpiryWarning.Controls.Add(Me.Label11)
        Me.pnlExpiryWarning.Location = New System.Drawing.Point(0, 0)
        Me.pnlExpiryWarning.Name = "pnlExpiryWarning"
        Me.pnlExpiryWarning.Size = New System.Drawing.Size(546, 315)
        Me.pnlExpiryWarning.TabIndex = 110
        Me.pnlExpiryWarning.Visible = False
        '
        'lblExpiryMessage
        '
        Me.lblExpiryMessage.AutoSize = True
        Me.lblExpiryMessage.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExpiryMessage.ForeColor = System.Drawing.Color.White
        Me.lblExpiryMessage.Location = New System.Drawing.Point(112, 50)
        Me.lblExpiryMessage.Name = "lblExpiryMessage"
        Me.lblExpiryMessage.Size = New System.Drawing.Size(48, 19)
        Me.lblExpiryMessage.TabIndex = 2
        Me.lblExpiryMessage.Text = "Expiry"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Castellar", 72.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Gold
        Me.Label11.Location = New System.Drawing.Point(16, 28)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(73, 116)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "!"
        '
        'utblAnalysis
        '
        Me.utblAnalysis.ActiveColumn = 4
        Me.utblAnalysis.ActiveRow = 0
        Me.utblAnalysis.BackColor = System.Drawing.Color.PapayaWhip
        Me.utblAnalysis.BorderColor = System.Drawing.Color.Gray
        Me.utblAnalysis.BorderThickness = 1
        Me.utblAnalysis.ColumnCount = 5
        Me.utblAnalysis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.utblAnalysis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.utblAnalysis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.utblAnalysis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.utblAnalysis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92.0!))
        Me.utblAnalysis.Controls.Add(Me.lblRecordUsage, 4, 1)
        Me.utblAnalysis.Controls.Add(Me.lblRemainder, 3, 1)
        Me.utblAnalysis.Controls.Add(Me.lblTotalFunds, 2, 1)
        Me.utblAnalysis.Controls.Add(Me.lblTotalBills, 1, 1)
        Me.utblAnalysis.Controls.Add(Me.lblRecordsAllowed, 4, 0)
        Me.utblAnalysis.Controls.Add(Me.Label4, 3, 0)
        Me.utblAnalysis.Controls.Add(Me.Label3, 2, 0)
        Me.utblAnalysis.Controls.Add(Me.Label2, 1, 0)
        Me.utblAnalysis.Controls.Add(Me.lblMilitary, 0, 0)
        Me.utblAnalysis.CornerRadius = 8
        Me.utblAnalysis.CriticalColor = System.Drawing.Color.Red
        Me.utblAnalysis.EmptyCellColor = System.Drawing.Color.Transparent
        Me.utblAnalysis.FilledColor = System.Drawing.Color.Transparent
        Me.utblAnalysis.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.utblAnalysis.Location = New System.Drawing.Point(13, 342)
        Me.utblAnalysis.Name = "utblAnalysis"
        Me.utblAnalysis.Percentage = 0R
        Me.utblAnalysis.ProgressFillDirection = DoBills.UsageTableLayoutPanel.FillDirection.BottomToTop
        Me.utblAnalysis.RowCount = 2
        Me.utblAnalysis.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.utblAnalysis.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.utblAnalysis.ShowBorder = False
        Me.utblAnalysis.Size = New System.Drawing.Size(518, 54)
        Me.utblAnalysis.TabIndex = 106
        Me.utblAnalysis.WarningColor = System.Drawing.Color.DarkOrange
        '
        'lblRecordUsage
        '
        Me.lblRecordUsage.AutoSize = True
        Me.lblRecordUsage.BackColor = System.Drawing.Color.Transparent
        Me.lblRecordUsage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblRecordUsage.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecordUsage.Location = New System.Drawing.Point(429, 20)
        Me.lblRecordUsage.Name = "lblRecordUsage"
        Me.lblRecordUsage.Size = New System.Drawing.Size(86, 34)
        Me.lblRecordUsage.TabIndex = 111
        Me.lblRecordUsage.Text = "0"
        Me.lblRecordUsage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblRemainder
        '
        Me.lblRemainder.BackColor = System.Drawing.Color.Transparent
        Me.lblRemainder.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblRemainder.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemainder.ForeColor = System.Drawing.Color.Black
        Me.lblRemainder.Location = New System.Drawing.Point(294, 20)
        Me.lblRemainder.Margin = New System.Windows.Forms.Padding(0)
        Me.lblRemainder.Name = "lblRemainder"
        Me.lblRemainder.Size = New System.Drawing.Size(132, 34)
        Me.lblRemainder.TabIndex = 110
        Me.lblRemainder.Text = "0.00"
        Me.lblRemainder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTotalFunds
        '
        Me.lblTotalFunds.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalFunds.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalFunds.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalFunds.ForeColor = System.Drawing.Color.Black
        Me.lblTotalFunds.Location = New System.Drawing.Point(162, 20)
        Me.lblTotalFunds.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTotalFunds.Name = "lblTotalFunds"
        Me.lblTotalFunds.Size = New System.Drawing.Size(132, 34)
        Me.lblTotalFunds.TabIndex = 109
        Me.lblTotalFunds.Text = "0.00"
        Me.lblTotalFunds.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTotalBills
        '
        Me.lblTotalBills.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalBills.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalBills.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalBills.ForeColor = System.Drawing.Color.Black
        Me.lblTotalBills.Location = New System.Drawing.Point(30, 20)
        Me.lblTotalBills.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTotalBills.Name = "lblTotalBills"
        Me.lblTotalBills.Size = New System.Drawing.Size(132, 34)
        Me.lblTotalBills.TabIndex = 108
        Me.lblTotalBills.Text = "0.00"
        Me.lblTotalBills.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblRecordsAllowed
        '
        Me.lblRecordsAllowed.AutoSize = True
        Me.lblRecordsAllowed.BackColor = System.Drawing.Color.Transparent
        Me.lblRecordsAllowed.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblRecordsAllowed.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblRecordsAllowed.Location = New System.Drawing.Point(426, 0)
        Me.lblRecordsAllowed.Margin = New System.Windows.Forms.Padding(0)
        Me.lblRecordsAllowed.Name = "lblRecordsAllowed"
        Me.lblRecordsAllowed.Size = New System.Drawing.Size(92, 20)
        Me.lblRecordsAllowed.TabIndex = 87
        Me.lblRecordsAllowed.Tag = "700"
        Me.lblRecordsAllowed.Text = "#"
        Me.lblRecordsAllowed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip.SetToolTip(Me.lblRecordsAllowed, "Upgade to unlimited.")
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label4.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(297, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(126, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Remainder"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label3.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(165, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(126, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Total Funds"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label2.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(33, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Total Bills"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'lblMilitary
        '
        Me.lblMilitary.AutoSize = True
        Me.lblMilitary.BackColor = System.Drawing.Color.Transparent
        Me.lblMilitary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblMilitary.Font = New System.Drawing.Font("Segoe MDL2 Assets", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMilitary.ForeColor = System.Drawing.Color.Orange
        Me.lblMilitary.Location = New System.Drawing.Point(3, 0)
        Me.lblMilitary.Name = "lblMilitary"
        Me.lblMilitary.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.utblAnalysis.SetRowSpan(Me.lblMilitary, 2)
        Me.lblMilitary.Size = New System.Drawing.Size(24, 54)
        Me.lblMilitary.TabIndex = 0
        Me.lblMilitary.Tag = "600"
        Me.lblMilitary.Text = ""
        Me.lblMilitary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip.SetToolTip(Me.lblMilitary, "Veteran Owned & Operated - Indiana, USA")
        '
        'tabBills
        '
        Me.tabBills.ActiveBackColor = System.Drawing.Color.LightSteelBlue
        Me.tabBills.ActiveForeColor = System.Drawing.Color.Black
        Me.tabBills.AssociatedGrid = Me.dgvBills
        Me.tabBills.BackColor = System.Drawing.Color.LightSteelBlue
        Me.tabBills.Corners.BottomLeft = 0
        Me.tabBills.Corners.BottomRight = 0
        Me.tabBills.Corners.TopLeft = 6
        Me.tabBills.Corners.TopRight = 0
        Me.tabBills.FlatAppearance.BorderSize = 0
        Me.tabBills.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSteelBlue
        Me.tabBills.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.tabBills.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tabBills.ForeColor = System.Drawing.Color.Black
        Me.tabBills.InactiveBackColor = System.Drawing.Color.Gray
        Me.tabBills.InactiveForeColor = System.Drawing.Color.White
        Me.tabBills.Location = New System.Drawing.Point(26, 35)
        Me.tabBills.Name = "tabBills"
        Me.tabBills.OffTop = 41
        Me.tabBills.OnTop = 35
        Me.tabBills.Padding = New System.Windows.Forms.Padding(12, 3, 3, 3)
        Me.tabBills.ParentTab = Nothing
        Me.tabBills.Size = New System.Drawing.Size(197, 35)
        Me.tabBills.TabIndex = 93
        Me.tabBills.Tag = "200"
        Me.tabBills.Text = "Bills"
        Me.tabBills.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.tabBills.UseVisualStyleBackColor = False
        '
        'tabFunds
        '
        Me.tabFunds.ActiveBackColor = System.Drawing.Color.FromArgb(CType(CType(179, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(190, Byte), Integer))
        Me.tabFunds.ActiveForeColor = System.Drawing.Color.Black
        Me.tabFunds.AssociatedGrid = Me.dgvFunds
        Me.tabFunds.BackColor = System.Drawing.Color.Gray
        Me.tabFunds.Corners.BottomLeft = 0
        Me.tabFunds.Corners.BottomRight = 0
        Me.tabFunds.Corners.TopLeft = 6
        Me.tabFunds.Corners.TopRight = 6
        Me.tabFunds.FlatAppearance.BorderSize = 0
        Me.tabFunds.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.tabFunds.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tabFunds.ForeColor = System.Drawing.Color.White
        Me.tabFunds.InactiveBackColor = System.Drawing.Color.Gray
        Me.tabFunds.InactiveForeColor = System.Drawing.Color.White
        Me.tabFunds.Location = New System.Drawing.Point(282, 41)
        Me.tabFunds.Name = "tabFunds"
        Me.tabFunds.OffTop = 41
        Me.tabFunds.OnTop = 35
        Me.tabFunds.ParentTab = Nothing
        Me.tabFunds.Size = New System.Drawing.Size(155, 35)
        Me.tabFunds.TabIndex = 96
        Me.tabFunds.Tag = "201"
        Me.tabFunds.Text = "Funds"
        Me.tabFunds.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.ActiveBackColor = System.Drawing.Color.LightSteelBlue
        Me.btnClear.ActiveForeColor = System.Drawing.Color.Black
        Me.btnClear.AssociatedGrid = Nothing
        Me.btnClear.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnClear.Corners.BottomLeft = 0
        Me.btnClear.Corners.BottomRight = 0
        Me.btnClear.Corners.TopLeft = 0
        Me.btnClear.Corners.TopRight = 6
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Segoe MDL2 Assets", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.Black
        Me.btnClear.InactiveBackColor = System.Drawing.Color.Gray
        Me.btnClear.InactiveForeColor = System.Drawing.Color.White
        Me.btnClear.IsTool = True
        Me.btnClear.Location = New System.Drawing.Point(247, 35)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.OffTop = 41
        Me.btnClear.OnTop = 35
        Me.btnClear.Padding = New System.Windows.Forms.Padding(8, 0, 0, 3)
        Me.btnClear.ParentTab = Me.tabBills
        Me.btnClear.Size = New System.Drawing.Size(29, 38)
        Me.btnClear.TabIndex = 95
        Me.btnClear.Tag = "102"
        Me.btnClear.Text = ""
        Me.ToolTip.SetToolTip(Me.btnClear, "Show all records.")
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnCalendar
        '
        Me.btnCalendar.ActiveBackColor = System.Drawing.Color.LightSteelBlue
        Me.btnCalendar.ActiveForeColor = System.Drawing.Color.Black
        Me.btnCalendar.AssociatedGrid = Nothing
        Me.btnCalendar.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnCalendar.Corners.BottomLeft = 0
        Me.btnCalendar.Corners.BottomRight = 0
        Me.btnCalendar.Corners.TopLeft = 0
        Me.btnCalendar.Corners.TopRight = 0
        Me.btnCalendar.FlatAppearance.BorderSize = 0
        Me.btnCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCalendar.Font = New System.Drawing.Font("Webdings", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.btnCalendar.ForeColor = System.Drawing.Color.Black
        Me.btnCalendar.InactiveBackColor = System.Drawing.Color.Gray
        Me.btnCalendar.InactiveForeColor = System.Drawing.Color.White
        Me.btnCalendar.IsTool = True
        Me.btnCalendar.Location = New System.Drawing.Point(222, 35)
        Me.btnCalendar.Name = "btnCalendar"
        Me.btnCalendar.OffTop = 41
        Me.btnCalendar.OnTop = 35
        Me.btnCalendar.Padding = New System.Windows.Forms.Padding(8, 0, 0, 3)
        Me.btnCalendar.ParentTab = Me.tabBills
        Me.btnCalendar.Size = New System.Drawing.Size(29, 38)
        Me.btnCalendar.TabIndex = 94
        Me.btnCalendar.Tag = "101"
        Me.btnCalendar.Text = "¦"
        Me.ToolTip.SetToolTip(Me.btnCalendar, "Select a due date.")
        Me.btnCalendar.UseVisualStyleBackColor = False
        '
        'frmDoBills
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DimGray
        Me.ClientSize = New System.Drawing.Size(545, 413)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnlAdvance)
        Me.Controls.Add(Me.lblUnlock)
        Me.Controls.Add(Me.dgvBills)
        Me.Controls.Add(Me.lblDoBills)
        Me.Controls.Add(Me.utblAnalysis)
        Me.Controls.Add(Me.dgvFunds)
        Me.Controls.Add(Me.pnlTitlebar)
        Me.Controls.Add(Me.tabBills)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnAdvance)
        Me.Controls.Add(Me.tabFunds)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalendar)
        Me.Controls.Add(Me.flyCalendar)
        Me.Controls.Add(Me.pnlUpgrade)
        Me.Controls.Add(Me.pnlMilitary)
        Me.Controls.Add(Me.pnlDelete)
        Me.Controls.Add(Me.pnlExpiryWarning)
        Me.Controls.Add(Me.pnlAbout)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDoBills"
        Me.ShowIcon = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        CType(Me.dgvBills, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picIcon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvFunds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flyCalendar.ResumeLayout(False)
        Me.pnlTitlebar.ResumeLayout(False)
        Me.pnlTitlebar.PerformLayout()
        Me.pnlAdvance.ResumeLayout(False)
        Me.pnlAdvance.PerformLayout()
        Me.grpMorD.ResumeLayout(False)
        Me.grpMorD.PerformLayout()
        Me.pnlDelete.ResumeLayout(False)
        Me.pnlDelete.PerformLayout()
        Me.pnlMilitary.ResumeLayout(False)
        Me.pnlMilitary.PerformLayout()
        Me.pnlUpgrade.ResumeLayout(False)
        Me.pnlUpgrade.PerformLayout()
        Me.mnuSettings.ResumeLayout(False)
        Me.pnlAbout.ResumeLayout(False)
        Me.pnlAbout.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlExpiryWarning.ResumeLayout(False)
        Me.pnlExpiryWarning.PerformLayout()
        Me.utblAnalysis.ResumeLayout(False)
        Me.utblAnalysis.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub



    Friend WithEvents btnAdvance As Label
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents btnSave As Label
    Friend WithEvents btnDelete As Label


    Friend WithEvents dgvBills As DataGridView
    Friend WithEvents dgvFunds As DataGridView
    Friend WithEvents btnClear As TabButton
    Friend WithEvents btnCalendar As TabButton
    Friend WithEvents tabBills As TabButton
    Friend WithEvents tabFunds As TabButton

    Friend WithEvents flyCalendar As FlowLayoutPanel
    Friend WithEvents MonthCalendar As MonthCalendar
    Friend WithEvents tipAbout As ToolTip
    Friend WithEvents pnlTitlebar As Panel
    Friend WithEvents btnMinimize As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents picIcon As PictureBox
    Friend WithEvents lblDoBills As Label
    Friend WithEvents pnlAdvance As Panel
    Friend WithEvents lblAdvance As Label
    Friend WithEvents txtAdvance As TextBox
    Friend WithEvents btnCommit As Label
    Friend WithEvents grpMorD As GroupBox
    Friend WithEvents radYears As RadioButton
    Friend WithEvents radDays As RadioButton
    Friend WithEvents radMonths As RadioButton
    Friend WithEvents pnlDelete As Panel
    Friend WithEvents lblDeleteMsg As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblDeleteTitle As Label
    Friend WithEvents btnDelYes As Button
    Friend WithEvents btnDelNo As Button

    Friend WithEvents pnlMilitary As Panel
    Friend WithEvents btnMilitaryNo As Button
    Friend WithEvents btnMilitaryYes As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblMilitaryPerks As Label
    Friend WithEvents utblAnalysis As UsageTableLayoutPanel
    Friend WithEvents lblMilitary As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblRecordUsage As Label
    Friend WithEvents lblRemainder As Label
    Friend WithEvents lblTotalFunds As Label
    Friend WithEvents lblTotalBills As Label
    Friend WithEvents lblRecordsAllowed As Label
    Friend WithEvents pnlUpgrade As Panel
    Friend WithEvents btnUpgradeNo As Button
    Friend WithEvents btnUpgradYes As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents btnChangeDB As Button
    Friend WithEvents mnuSettings As ContextMenuStrip
    Friend WithEvents mnuDataLocation As ToolStripMenuItem
    Friend WithEvents mnuBackupLoction As ToolStripMenuItem
    Friend WithEvents mnuRunBackup As ToolStripMenuItem
    Friend WithEvents pnlAbout As Panel
    Friend WithEvents lblAbout As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnFreeby As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblUnlock As Label
    Friend WithEvents pnlExpiryWarning As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents lblExpiryMessage As Label
    Friend WithEvents Label13 As Label
End Class

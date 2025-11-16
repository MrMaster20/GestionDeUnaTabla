namespace GestionDeUnaTabla
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label iDLabel;
            System.Windows.Forms.Label fotoLabel;
            System.Windows.Forms.Label nombreLabel;
            System.Windows.Forms.Label desarrolladoraLabel;
            System.Windows.Forms.Label fchLanzamientoLabel;
            System.Windows.Forms.Label tipoJuegoLabel;
            System.Windows.Forms.Label plataformaLabel;
            System.Windows.Forms.Label estadoLabel;
            System.Windows.Forms.Label precioLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.BotonInicio = new FontAwesome.Sharp.IconButton();
            this.BotonAtras = new FontAwesome.Sharp.IconButton();
            this.NumeroPagina = new System.Windows.Forms.Label();
            this.BotonSiguiente = new FontAwesome.Sharp.IconButton();
            this.BotonFinal = new FontAwesome.Sharp.IconButton();
            this.BotonMas = new FontAwesome.Sharp.IconButton();
            this.BotonMenos = new FontAwesome.Sharp.IconButton();
            this.BotonEditar = new FontAwesome.Sharp.IconButton();
            this.BotonGuardar = new FontAwesome.Sharp.IconButton();
            this.CajaTextoBuscar = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.CajaComboBuscar = new System.Windows.Forms.ComboBox();
            this.BotonBuscar = new FontAwesome.Sharp.IconButton();
            this.iconSplitButton1 = new FontAwesome.Sharp.IconSplitButton();
            this.juegosBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.juegosBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.LabeliD = new System.Windows.Forms.Label();
            this.fotoPictureBox = new System.Windows.Forms.PictureBox();
            this.CajaTextoNombre = new System.Windows.Forms.TextBox();
            this.CajaTextoDesarrolladora = new System.Windows.Forms.TextBox();
            this.fchLanzamientoDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.CajaComboTipoJuego = new System.Windows.Forms.ComboBox();
            this.CajaTextoPlataforma = new System.Windows.Forms.ComboBox();
            this.CajaTextoEstado = new System.Windows.Forms.ComboBox();
            this.CajaTextoPrecio = new System.Windows.Forms.TextBox();
            this.BotonAceptar = new FontAwesome.Sharp.IconButton();
            this.BotonCancelar = new FontAwesome.Sharp.IconButton();
            this.BotonImprimir = new FontAwesome.Sharp.IconButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.juegosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.juegosDataSet = new GestionDeUnaTabla.JuegosDataSet();
            this.juegosTableAdapter = new GestionDeUnaTabla.JuegosDataSetTableAdapters.JuegosTableAdapter();
            this.tableAdapterManager = new GestionDeUnaTabla.JuegosDataSetTableAdapters.TableAdapterManager();
            iDLabel = new System.Windows.Forms.Label();
            fotoLabel = new System.Windows.Forms.Label();
            nombreLabel = new System.Windows.Forms.Label();
            desarrolladoraLabel = new System.Windows.Forms.Label();
            fchLanzamientoLabel = new System.Windows.Forms.Label();
            tipoJuegoLabel = new System.Windows.Forms.Label();
            plataformaLabel = new System.Windows.Forms.Label();
            estadoLabel = new System.Windows.Forms.Label();
            precioLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.juegosBindingNavigator)).BeginInit();
            this.juegosBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fotoPictureBox)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.juegosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.juegosDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // iDLabel
            // 
            iDLabel.AutoSize = true;
            iDLabel.BackColor = System.Drawing.Color.Transparent;
            iDLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            iDLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            iDLabel.Location = new System.Drawing.Point(533, 219);
            iDLabel.Name = "iDLabel";
            iDLabel.Size = new System.Drawing.Size(46, 25);
            iDLabel.TabIndex = 14;
            iDLabel.Text = "ID:";
            // 
            // fotoLabel
            // 
            fotoLabel.AutoSize = true;
            fotoLabel.BackColor = System.Drawing.Color.Transparent;
            fotoLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fotoLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            fotoLabel.Location = new System.Drawing.Point(253, 191);
            fotoLabel.Name = "fotoLabel";
            fotoLabel.Size = new System.Drawing.Size(110, 25);
            fotoLabel.TabIndex = 16;
            fotoLabel.Text = "Caratula:";
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.BackColor = System.Drawing.Color.Transparent;
            nombreLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            nombreLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            nombreLabel.Location = new System.Drawing.Point(533, 261);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new System.Drawing.Size(103, 25);
            nombreLabel.TabIndex = 18;
            nombreLabel.Text = "Nombre:";
            // 
            // desarrolladoraLabel
            // 
            desarrolladoraLabel.AutoSize = true;
            desarrolladoraLabel.BackColor = System.Drawing.Color.Transparent;
            desarrolladoraLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            desarrolladoraLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            desarrolladoraLabel.Location = new System.Drawing.Point(533, 304);
            desarrolladoraLabel.Name = "desarrolladoraLabel";
            desarrolladoraLabel.Size = new System.Drawing.Size(176, 25);
            desarrolladoraLabel.TabIndex = 20;
            desarrolladoraLabel.Text = "Desarrolladora:";
            // 
            // fchLanzamientoLabel
            // 
            fchLanzamientoLabel.AutoSize = true;
            fchLanzamientoLabel.BackColor = System.Drawing.Color.Transparent;
            fchLanzamientoLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            fchLanzamientoLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            fchLanzamientoLabel.Location = new System.Drawing.Point(533, 356);
            fchLanzamientoLabel.Name = "fchLanzamientoLabel";
            fchLanzamientoLabel.Size = new System.Drawing.Size(197, 25);
            fchLanzamientoLabel.TabIndex = 22;
            fchLanzamientoLabel.Text = "Fch Lanzamiento:";
            // 
            // tipoJuegoLabel
            // 
            tipoJuegoLabel.AutoSize = true;
            tipoJuegoLabel.BackColor = System.Drawing.Color.Transparent;
            tipoJuegoLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            tipoJuegoLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            tipoJuegoLabel.Location = new System.Drawing.Point(533, 403);
            tipoJuegoLabel.Name = "tipoJuegoLabel";
            tipoJuegoLabel.Size = new System.Drawing.Size(133, 25);
            tipoJuegoLabel.TabIndex = 24;
            tipoJuegoLabel.Text = "Tipo Juego:";
            // 
            // plataformaLabel
            // 
            plataformaLabel.AutoSize = true;
            plataformaLabel.BackColor = System.Drawing.Color.Transparent;
            plataformaLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            plataformaLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            plataformaLabel.Location = new System.Drawing.Point(533, 448);
            plataformaLabel.Name = "plataformaLabel";
            plataformaLabel.Size = new System.Drawing.Size(138, 25);
            plataformaLabel.TabIndex = 26;
            plataformaLabel.Text = "Plataforma:";
            // 
            // estadoLabel
            // 
            estadoLabel.AutoSize = true;
            estadoLabel.BackColor = System.Drawing.Color.Transparent;
            estadoLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            estadoLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            estadoLabel.Location = new System.Drawing.Point(533, 491);
            estadoLabel.Name = "estadoLabel";
            estadoLabel.Size = new System.Drawing.Size(92, 25);
            estadoLabel.TabIndex = 28;
            estadoLabel.Text = "Estado:";
            // 
            // precioLabel
            // 
            precioLabel.AutoSize = true;
            precioLabel.BackColor = System.Drawing.Color.Transparent;
            precioLabel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold);
            precioLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            precioLabel.Location = new System.Drawing.Point(533, 533);
            precioLabel.Name = "precioLabel";
            precioLabel.Size = new System.Drawing.Size(85, 25);
            precioLabel.TabIndex = 30;
            precioLabel.Text = "Precio:";
            // 
            // BotonInicio
            // 
            this.BotonInicio.BackColor = System.Drawing.Color.Transparent;
            this.BotonInicio.IconChar = FontAwesome.Sharp.IconChar.FastBackward;
            this.BotonInicio.IconColor = System.Drawing.Color.DarkOrange;
            this.BotonInicio.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonInicio.IconSize = 35;
            this.BotonInicio.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonInicio.Location = new System.Drawing.Point(6, 19);
            this.BotonInicio.Name = "BotonInicio";
            this.BotonInicio.Size = new System.Drawing.Size(40, 40);
            this.BotonInicio.TabIndex = 0;
            this.BotonInicio.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BotonInicio.UseVisualStyleBackColor = false;
            this.BotonInicio.Click += new System.EventHandler(this.BotonInicio_Click);
            // 
            // BotonAtras
            // 
            this.BotonAtras.BackColor = System.Drawing.Color.Transparent;
            this.BotonAtras.IconChar = FontAwesome.Sharp.IconChar.BackwardStep;
            this.BotonAtras.IconColor = System.Drawing.Color.DarkOrange;
            this.BotonAtras.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonAtras.IconSize = 35;
            this.BotonAtras.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonAtras.Location = new System.Drawing.Point(52, 19);
            this.BotonAtras.Name = "BotonAtras";
            this.BotonAtras.Size = new System.Drawing.Size(40, 40);
            this.BotonAtras.TabIndex = 1;
            this.BotonAtras.UseVisualStyleBackColor = false;
            this.BotonAtras.Click += new System.EventHandler(this.BotonAtras_Click);
            // 
            // NumeroPagina
            // 
            this.NumeroPagina.AutoSize = true;
            this.NumeroPagina.BackColor = System.Drawing.Color.Transparent;
            this.NumeroPagina.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NumeroPagina.ForeColor = System.Drawing.Color.Gainsboro;
            this.NumeroPagina.Location = new System.Drawing.Point(98, 28);
            this.NumeroPagina.Name = "NumeroPagina";
            this.NumeroPagina.Size = new System.Drawing.Size(81, 20);
            this.NumeroPagina.TabIndex = 2;
            this.NumeroPagina.Text = "Pagina N";
            this.NumeroPagina.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BotonSiguiente
            // 
            this.BotonSiguiente.BackColor = System.Drawing.Color.Transparent;
            this.BotonSiguiente.IconChar = FontAwesome.Sharp.IconChar.ForwardStep;
            this.BotonSiguiente.IconColor = System.Drawing.Color.DarkOrange;
            this.BotonSiguiente.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonSiguiente.IconSize = 35;
            this.BotonSiguiente.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonSiguiente.Location = new System.Drawing.Point(185, 19);
            this.BotonSiguiente.Name = "BotonSiguiente";
            this.BotonSiguiente.Size = new System.Drawing.Size(40, 40);
            this.BotonSiguiente.TabIndex = 3;
            this.BotonSiguiente.UseVisualStyleBackColor = false;
            this.BotonSiguiente.Click += new System.EventHandler(this.BotonSiguiente_Click);
            // 
            // BotonFinal
            // 
            this.BotonFinal.BackColor = System.Drawing.Color.Transparent;
            this.BotonFinal.IconChar = FontAwesome.Sharp.IconChar.ForwardFast;
            this.BotonFinal.IconColor = System.Drawing.Color.DarkOrange;
            this.BotonFinal.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonFinal.IconSize = 35;
            this.BotonFinal.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonFinal.Location = new System.Drawing.Point(231, 19);
            this.BotonFinal.Name = "BotonFinal";
            this.BotonFinal.Size = new System.Drawing.Size(40, 40);
            this.BotonFinal.TabIndex = 4;
            this.BotonFinal.UseVisualStyleBackColor = false;
            this.BotonFinal.Click += new System.EventHandler(this.BotonFinal_Click);
            // 
            // BotonMas
            // 
            this.BotonMas.BackColor = System.Drawing.Color.Transparent;
            this.BotonMas.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.BotonMas.IconColor = System.Drawing.Color.Green;
            this.BotonMas.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.BotonMas.IconSize = 35;
            this.BotonMas.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonMas.Location = new System.Drawing.Point(321, 19);
            this.BotonMas.Name = "BotonMas";
            this.BotonMas.Size = new System.Drawing.Size(40, 40);
            this.BotonMas.TabIndex = 5;
            this.BotonMas.UseVisualStyleBackColor = false;
            this.BotonMas.Click += new System.EventHandler(this.BotonMas_Click);
            // 
            // BotonMenos
            // 
            this.BotonMenos.BackColor = System.Drawing.Color.Transparent;
            this.BotonMenos.IconChar = FontAwesome.Sharp.IconChar.Minus;
            this.BotonMenos.IconColor = System.Drawing.Color.Red;
            this.BotonMenos.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.BotonMenos.IconSize = 35;
            this.BotonMenos.Location = new System.Drawing.Point(367, 19);
            this.BotonMenos.Name = "BotonMenos";
            this.BotonMenos.Size = new System.Drawing.Size(40, 40);
            this.BotonMenos.TabIndex = 6;
            this.BotonMenos.UseVisualStyleBackColor = false;
            // 
            // BotonEditar
            // 
            this.BotonEditar.BackColor = System.Drawing.Color.Transparent;
            this.BotonEditar.IconChar = FontAwesome.Sharp.IconChar.Edit;
            this.BotonEditar.IconColor = System.Drawing.Color.SandyBrown;
            this.BotonEditar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.BotonEditar.IconSize = 35;
            this.BotonEditar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonEditar.Location = new System.Drawing.Point(456, 19);
            this.BotonEditar.Name = "BotonEditar";
            this.BotonEditar.Size = new System.Drawing.Size(40, 40);
            this.BotonEditar.TabIndex = 7;
            this.BotonEditar.UseVisualStyleBackColor = false;
            // 
            // BotonGuardar
            // 
            this.BotonGuardar.BackColor = System.Drawing.Color.Transparent;
            this.BotonGuardar.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.BotonGuardar.IconColor = System.Drawing.Color.Peru;
            this.BotonGuardar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.BotonGuardar.IconSize = 35;
            this.BotonGuardar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonGuardar.Location = new System.Drawing.Point(502, 19);
            this.BotonGuardar.Name = "BotonGuardar";
            this.BotonGuardar.Size = new System.Drawing.Size(40, 40);
            this.BotonGuardar.TabIndex = 8;
            this.BotonGuardar.UseVisualStyleBackColor = false;
            // 
            // CajaTextoBuscar
            // 
            this.CajaTextoBuscar.Location = new System.Drawing.Point(721, 31);
            this.CajaTextoBuscar.Name = "CajaTextoBuscar";
            this.CajaTextoBuscar.Size = new System.Drawing.Size(180, 20);
            this.CajaTextoBuscar.TabIndex = 9;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // CajaComboBuscar
            // 
            this.CajaComboBuscar.FormattingEnabled = true;
            this.CajaComboBuscar.Location = new System.Drawing.Point(585, 30);
            this.CajaComboBuscar.Name = "CajaComboBuscar";
            this.CajaComboBuscar.Size = new System.Drawing.Size(130, 21);
            this.CajaComboBuscar.TabIndex = 11;
            // 
            // BotonBuscar
            // 
            this.BotonBuscar.BackColor = System.Drawing.Color.Transparent;
            this.BotonBuscar.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.BotonBuscar.IconColor = System.Drawing.Color.DarkOrange;
            this.BotonBuscar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonBuscar.IconSize = 35;
            this.BotonBuscar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonBuscar.Location = new System.Drawing.Point(907, 19);
            this.BotonBuscar.Name = "BotonBuscar";
            this.BotonBuscar.Size = new System.Drawing.Size(40, 40);
            this.BotonBuscar.TabIndex = 12;
            this.BotonBuscar.UseVisualStyleBackColor = false;
            // 
            // iconSplitButton1
            // 
            this.iconSplitButton1.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            this.iconSplitButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconSplitButton1.IconColor = System.Drawing.Color.Black;
            this.iconSplitButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconSplitButton1.IconSize = 48;
            this.iconSplitButton1.Name = "iconSplitButton1";
            this.iconSplitButton1.Rotation = 0D;
            this.iconSplitButton1.Size = new System.Drawing.Size(23, 23);
            this.iconSplitButton1.Text = "iconSplitButton1";
            // 
            // juegosBindingNavigator
            // 
            this.juegosBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.juegosBindingNavigator.BindingSource = this.juegosBindingSource;
            this.juegosBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.juegosBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.juegosBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.juegosBindingNavigatorSaveItem});
            this.juegosBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.juegosBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.juegosBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.juegosBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.juegosBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.juegosBindingNavigator.Name = "juegosBindingNavigator";
            this.juegosBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.juegosBindingNavigator.Size = new System.Drawing.Size(1385, 25);
            this.juegosBindingNavigator.TabIndex = 13;
            this.juegosBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Agregar nuevo";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(37, 22);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Número total de elementos";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Eliminar";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Mover primero";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Mover anterior";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Posición";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Posición actual";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Mover siguiente";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Mover último";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // juegosBindingNavigatorSaveItem
            // 
            this.juegosBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.juegosBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("juegosBindingNavigatorSaveItem.Image")));
            this.juegosBindingNavigatorSaveItem.Name = "juegosBindingNavigatorSaveItem";
            this.juegosBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.juegosBindingNavigatorSaveItem.Text = "Guardar datos";
            this.juegosBindingNavigatorSaveItem.Click += new System.EventHandler(this.juegosBindingNavigatorSaveItem_Click);
            // 
            // LabeliD
            // 
            this.LabeliD.BackColor = System.Drawing.SystemColors.Window;
            this.LabeliD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LabeliD.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.juegosBindingSource, "ID", true));
            this.LabeliD.Font = new System.Drawing.Font("Segoe UI Symbol", 12F, System.Drawing.FontStyle.Bold);
            this.LabeliD.ForeColor = System.Drawing.Color.Black;
            this.LabeliD.Location = new System.Drawing.Point(740, 221);
            this.LabeliD.Name = "LabeliD";
            this.LabeliD.Size = new System.Drawing.Size(240, 23);
            this.LabeliD.TabIndex = 15;
            this.LabeliD.Text = "1";
            this.LabeliD.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.LabeliD.Click += new System.EventHandler(this.LabeliD_Click);
            // 
            // fotoPictureBox
            // 
            this.fotoPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.fotoPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.juegosBindingSource, "Foto", true));
            this.fotoPictureBox.Location = new System.Drawing.Point(258, 219);
            this.fotoPictureBox.Name = "fotoPictureBox";
            this.fotoPictureBox.Size = new System.Drawing.Size(250, 360);
            this.fotoPictureBox.TabIndex = 17;
            this.fotoPictureBox.TabStop = false;
            // 
            // CajaTextoNombre
            // 
            this.CajaTextoNombre.BackColor = System.Drawing.SystemColors.Window;
            this.CajaTextoNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CajaTextoNombre.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.juegosBindingSource, "Nombre", true));
            this.CajaTextoNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.CajaTextoNombre.ForeColor = System.Drawing.Color.Black;
            this.CajaTextoNombre.Location = new System.Drawing.Point(740, 263);
            this.CajaTextoNombre.Name = "CajaTextoNombre";
            this.CajaTextoNombre.Size = new System.Drawing.Size(240, 23);
            this.CajaTextoNombre.TabIndex = 19;
            // 
            // CajaTextoDesarrolladora
            // 
            this.CajaTextoDesarrolladora.BackColor = System.Drawing.SystemColors.Window;
            this.CajaTextoDesarrolladora.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CajaTextoDesarrolladora.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.juegosBindingSource, "Desarrolladora", true));
            this.CajaTextoDesarrolladora.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.CajaTextoDesarrolladora.ForeColor = System.Drawing.Color.Black;
            this.CajaTextoDesarrolladora.Location = new System.Drawing.Point(739, 309);
            this.CajaTextoDesarrolladora.Name = "CajaTextoDesarrolladora";
            this.CajaTextoDesarrolladora.Size = new System.Drawing.Size(240, 23);
            this.CajaTextoDesarrolladora.TabIndex = 21;
            // 
            // fchLanzamientoDateTimePicker
            // 
            this.fchLanzamientoDateTimePicker.CalendarMonthBackground = System.Drawing.Color.White;
            this.fchLanzamientoDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.juegosBindingSource, "FchLanzamiento", true));
            this.fchLanzamientoDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.fchLanzamientoDateTimePicker.Location = new System.Drawing.Point(740, 359);
            this.fchLanzamientoDateTimePicker.Name = "fchLanzamientoDateTimePicker";
            this.fchLanzamientoDateTimePicker.Size = new System.Drawing.Size(240, 23);
            this.fchLanzamientoDateTimePicker.TabIndex = 23;
            // 
            // CajaComboTipoJuego
            // 
            this.CajaComboTipoJuego.BackColor = System.Drawing.SystemColors.Window;
            this.CajaComboTipoJuego.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.juegosBindingSource, "TipoJuego", true));
            this.CajaComboTipoJuego.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.CajaComboTipoJuego.FormattingEnabled = true;
            this.CajaComboTipoJuego.Location = new System.Drawing.Point(740, 404);
            this.CajaComboTipoJuego.Name = "CajaComboTipoJuego";
            this.CajaComboTipoJuego.Size = new System.Drawing.Size(240, 24);
            this.CajaComboTipoJuego.TabIndex = 25;
            // 
            // CajaTextoPlataforma
            // 
            this.CajaTextoPlataforma.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.juegosBindingSource, "Plataforma", true));
            this.CajaTextoPlataforma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.CajaTextoPlataforma.FormattingEnabled = true;
            this.CajaTextoPlataforma.Location = new System.Drawing.Point(740, 449);
            this.CajaTextoPlataforma.Name = "CajaTextoPlataforma";
            this.CajaTextoPlataforma.Size = new System.Drawing.Size(240, 24);
            this.CajaTextoPlataforma.TabIndex = 27;
            // 
            // CajaTextoEstado
            // 
            this.CajaTextoEstado.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.juegosBindingSource, "Estado", true));
            this.CajaTextoEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.CajaTextoEstado.FormattingEnabled = true;
            this.CajaTextoEstado.Location = new System.Drawing.Point(740, 492);
            this.CajaTextoEstado.Name = "CajaTextoEstado";
            this.CajaTextoEstado.Size = new System.Drawing.Size(240, 24);
            this.CajaTextoEstado.TabIndex = 29;
            // 
            // CajaTextoPrecio
            // 
            this.CajaTextoPrecio.BackColor = System.Drawing.SystemColors.Window;
            this.CajaTextoPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CajaTextoPrecio.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.juegosBindingSource, "Precio", true));
            this.CajaTextoPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.CajaTextoPrecio.ForeColor = System.Drawing.Color.Black;
            this.CajaTextoPrecio.Location = new System.Drawing.Point(740, 538);
            this.CajaTextoPrecio.Name = "CajaTextoPrecio";
            this.CajaTextoPrecio.Size = new System.Drawing.Size(240, 23);
            this.CajaTextoPrecio.TabIndex = 31;
            // 
            // BotonAceptar
            // 
            this.BotonAceptar.BackColor = System.Drawing.Color.Transparent;
            this.BotonAceptar.IconChar = FontAwesome.Sharp.IconChar.Check;
            this.BotonAceptar.IconColor = System.Drawing.Color.ForestGreen;
            this.BotonAceptar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonAceptar.IconSize = 35;
            this.BotonAceptar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonAceptar.Location = new System.Drawing.Point(1069, 292);
            this.BotonAceptar.Name = "BotonAceptar";
            this.BotonAceptar.Size = new System.Drawing.Size(40, 40);
            this.BotonAceptar.TabIndex = 32;
            this.BotonAceptar.UseVisualStyleBackColor = false;
            // 
            // BotonCancelar
            // 
            this.BotonCancelar.BackColor = System.Drawing.Color.Transparent;
            this.BotonCancelar.IconChar = FontAwesome.Sharp.IconChar.X;
            this.BotonCancelar.IconColor = System.Drawing.Color.Red;
            this.BotonCancelar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonCancelar.IconSize = 30;
            this.BotonCancelar.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BotonCancelar.Location = new System.Drawing.Point(1069, 388);
            this.BotonCancelar.Name = "BotonCancelar";
            this.BotonCancelar.Size = new System.Drawing.Size(40, 40);
            this.BotonCancelar.TabIndex = 33;
            this.BotonCancelar.UseVisualStyleBackColor = false;
            // 
            // BotonImprimir
            // 
            this.BotonImprimir.BackColor = System.Drawing.Color.Transparent;
            this.BotonImprimir.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.BotonImprimir.IconColor = System.Drawing.Color.Orange;
            this.BotonImprimir.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.BotonImprimir.IconSize = 35;
            this.BotonImprimir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonImprimir.Location = new System.Drawing.Point(1069, 476);
            this.BotonImprimir.Name = "BotonImprimir";
            this.BotonImprimir.Size = new System.Drawing.Size(40, 40);
            this.BotonImprimir.TabIndex = 34;
            this.BotonImprimir.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.groupBox1.Controls.Add(this.BotonInicio);
            this.groupBox1.Controls.Add(this.BotonAtras);
            this.groupBox1.Controls.Add(this.NumeroPagina);
            this.groupBox1.Controls.Add(this.BotonSiguiente);
            this.groupBox1.Controls.Add(this.BotonFinal);
            this.groupBox1.Controls.Add(this.BotonMas);
            this.groupBox1.Controls.Add(this.BotonMenos);
            this.groupBox1.Controls.Add(this.BotonEditar);
            this.groupBox1.Controls.Add(this.BotonGuardar);
            this.groupBox1.Controls.Add(this.CajaComboBuscar);
            this.groupBox1.Controls.Add(this.BotonBuscar);
            this.groupBox1.Controls.Add(this.CajaTextoBuscar);
            this.groupBox1.Location = new System.Drawing.Point(208, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(953, 72);
            this.groupBox1.TabIndex = 35;
            this.groupBox1.TabStop = false;
            // 
            // juegosBindingSource
            // 
            this.juegosBindingSource.DataMember = "Juegos";
            this.juegosBindingSource.DataSource = this.juegosDataSet;
            // 
            // juegosDataSet
            // 
            this.juegosDataSet.DataSetName = "JuegosDataSet";
            this.juegosDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // juegosTableAdapter
            // 
            this.juegosTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.JuegosTableAdapter = this.juegosTableAdapter;
            this.tableAdapterManager.UpdateOrder = GestionDeUnaTabla.JuegosDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(242)))), ((int)(((byte)(240)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1385, 830);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.BotonImprimir);
            this.Controls.Add(this.BotonCancelar);
            this.Controls.Add(this.BotonAceptar);
            this.Controls.Add(iDLabel);
            this.Controls.Add(this.LabeliD);
            this.Controls.Add(fotoLabel);
            this.Controls.Add(this.fotoPictureBox);
            this.Controls.Add(nombreLabel);
            this.Controls.Add(this.CajaTextoNombre);
            this.Controls.Add(desarrolladoraLabel);
            this.Controls.Add(this.CajaTextoDesarrolladora);
            this.Controls.Add(fchLanzamientoLabel);
            this.Controls.Add(this.fchLanzamientoDateTimePicker);
            this.Controls.Add(tipoJuegoLabel);
            this.Controls.Add(this.CajaComboTipoJuego);
            this.Controls.Add(plataformaLabel);
            this.Controls.Add(this.CajaTextoPlataforma);
            this.Controls.Add(estadoLabel);
            this.Controls.Add(this.CajaTextoEstado);
            this.Controls.Add(precioLabel);
            this.Controls.Add(this.CajaTextoPrecio);
            this.Controls.Add(this.juegosBindingNavigator);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.juegosBindingNavigator)).EndInit();
            this.juegosBindingNavigator.ResumeLayout(false);
            this.juegosBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fotoPictureBox)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.juegosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.juegosDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private FontAwesome.Sharp.IconButton BotonInicio;
        private FontAwesome.Sharp.IconButton BotonAtras;
        private System.Windows.Forms.Label NumeroPagina;
        private FontAwesome.Sharp.IconButton BotonSiguiente;
        private FontAwesome.Sharp.IconButton BotonFinal;
        private FontAwesome.Sharp.IconButton BotonMas;
        private FontAwesome.Sharp.IconButton BotonMenos;
        private FontAwesome.Sharp.IconButton BotonEditar;
        private FontAwesome.Sharp.IconButton BotonGuardar;
        private System.Windows.Forms.TextBox CajaTextoBuscar;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ComboBox CajaComboBuscar;
        private FontAwesome.Sharp.IconButton BotonBuscar;
        private FontAwesome.Sharp.IconSplitButton iconSplitButton1;
        private JuegosDataSet juegosDataSet;
        private System.Windows.Forms.BindingSource juegosBindingSource;
        private JuegosDataSetTableAdapters.JuegosTableAdapter juegosTableAdapter;
        private JuegosDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator juegosBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton juegosBindingNavigatorSaveItem;
        private System.Windows.Forms.Label LabeliD;
        private System.Windows.Forms.PictureBox fotoPictureBox;
        private System.Windows.Forms.TextBox CajaTextoNombre;
        private System.Windows.Forms.TextBox CajaTextoDesarrolladora;
        private System.Windows.Forms.DateTimePicker fchLanzamientoDateTimePicker;
        private System.Windows.Forms.ComboBox CajaComboTipoJuego;
        private System.Windows.Forms.ComboBox CajaTextoPlataforma;
        private System.Windows.Forms.ComboBox CajaTextoEstado;
        private System.Windows.Forms.TextBox CajaTextoPrecio;
        private FontAwesome.Sharp.IconButton BotonAceptar;
        private FontAwesome.Sharp.IconButton BotonCancelar;
        private FontAwesome.Sharp.IconButton BotonImprimir;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}


using System.Data;
using System.Xml;

namespace ArchivosXML
{
    public partial class Form1 : Form
    {
        private string archivoActual = string.Empty;
        private DataTable? dataTableXML;

        public Form1()
        {
            InitializeComponent();
            dataGridViewXML.AllowUserToAddRows = true;
            dataGridViewXML.AllowUserToDeleteRows = false;
        }

        // Abrir y mostrar archivo XML
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos XML (*.xml)|*.xml|Todos los archivos (*.*)|*.*";
                openFileDialog.Title = "Seleccionar archivo XML";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    archivoActual = openFileDialog.FileName;
                    txtRutaArchivo.Text = archivoActual;
                    CargarXML(archivoActual);
                    MostrarPropiedades(archivoActual);
                }
            }
        }

        // Cargar y mostrar XML en DataGridView
        private void CargarXML(string rutaArchivo)
        {
            try
            {
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(rutaArchivo);

                if (dataSet.Tables.Count > 0)
                {
                    dataTableXML = dataSet.Tables[0].Copy();
                    dataGridViewXML.DataSource = dataTableXML;
                    MessageBox.Show("Archivo XML cargado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("El archivo XML no contiene tablas de datos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el archivo XML: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Crear nuevo archivo XML vacío con columnas personalizadas
        private void btnCrear_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
                saveFileDialog.Title = "Crear archivo XML";
                saveFileDialog.FileName = "nuevo_archivo.xml";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Preguntar cuántas columnas desea
                        string? cantidadStr = Microsoft.VisualBasic.Interaction.InputBox(
                            "¿Cuántas columnas desea crear?",
                            "Número de Columnas",
                            "3");

                        if (string.IsNullOrWhiteSpace(cantidadStr))
                        {
                            MessageBox.Show("Operación cancelada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        if (!int.TryParse(cantidadStr, out int cantidadColumnas) || cantidadColumnas <= 0)
                        {
                            MessageBox.Show("Debe ingresar un número válido mayor a 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Crear DataTable vacío
                        dataTableXML = new DataTable("Datos");

                        // Solicitar el nombre de cada columna
                        for (int i = 0; i < cantidadColumnas; i++)
                        {
                            string? nombreColumna = Microsoft.VisualBasic.Interaction.InputBox(
                                $"Ingrese el nombre de la columna {i + 1}:",
                                "Nombre de Columna",
                                $"Columna{i + 1}");

                            if (string.IsNullOrWhiteSpace(nombreColumna))
                            {
                                nombreColumna = $"Columna{i + 1}";
                            }

                            // Validar que el nombre de columna no esté duplicado
                            if (dataTableXML.Columns.Contains(nombreColumna))
                            {
                                MessageBox.Show($"El nombre '{nombreColumna}' ya existe. Se agregará un sufijo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                nombreColumna = $"{nombreColumna}_{i + 1}";
                            }

                            dataTableXML.Columns.Add(nombreColumna, typeof(string));
                        }

                        // Crear estructura XML vacía con solo el elemento raíz
                        XmlDocument xmlDoc = new XmlDocument();
                        
                        // Declaración XML
                        XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                        xmlDoc.AppendChild(xmlDeclaration);

                        // Elemento raíz vacío
                        XmlElement root = xmlDoc.CreateElement("Datos");
                        xmlDoc.AppendChild(root);

                        // Guardar archivo vacío
                        xmlDoc.Save(saveFileDialog.FileName);

                        archivoActual = saveFileDialog.FileName;
                        txtRutaArchivo.Text = archivoActual;
                        
                        // Vincular el DataTable al DataGridView
                        dataGridViewXML.DataSource = dataTableXML;

                        MessageBox.Show($"Archivo XML vacío creado exitosamente con {cantidadColumnas} columnas.\nAhora puede agregar datos con el botón 'Agregar Fila'.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        MostrarPropiedades(archivoActual);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al crear el archivo XML: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Renombrar archivo
        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
            {
                MessageBox.Show("Primero debe abrir o crear un archivo XML.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombreActual = Path.GetFileName(archivoActual);
            string directorio = Path.GetDirectoryName(archivoActual) ?? string.Empty;

            string? nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese el nuevo nombre del archivo (con extensión .xml):",
                "Renombrar Archivo",
                nombreActual);

            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                try
                {
                    if (!nuevoNombre.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    {
                        nuevoNombre += ".xml";
                    }

                    string nuevaRuta = Path.Combine(directorio, nuevoNombre);

                    if (File.Exists(nuevaRuta))
                    {
                        MessageBox.Show("Ya existe un archivo con ese nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    File.Move(archivoActual, nuevaRuta);
                    archivoActual = nuevaRuta;
                    txtRutaArchivo.Text = archivoActual;

                    MessageBox.Show("Archivo renombrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarPropiedades(archivoActual);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al renombrar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Eliminar archivo
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
            {
                MessageBox.Show("Primero debe abrir o crear un archivo XML.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el archivo?\n{archivoActual}",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    File.Delete(archivoActual);
                    dataGridViewXML.DataSource = null;
                    dataGridViewPropiedades.DataSource = null;
                    txtRutaArchivo.Clear();
                    archivoActual = string.Empty;
                    dataTableXML = null;

                    MessageBox.Show("Archivo eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Copiar archivo
        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
            {
                MessageBox.Show("Primero debe abrir o crear un archivo XML.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
                saveFileDialog.Title = "Copiar archivo XML";
                saveFileDialog.FileName = Path.GetFileNameWithoutExtension(archivoActual) + "_copia.xml";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Copy(archivoActual, saveFileDialog.FileName, true);
                        MessageBox.Show($"Archivo copiado exitosamente a:\n{saveFileDialog.FileName}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al copiar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Mover archivo
        private void btnMover_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
            {
                MessageBox.Show("Primero debe abrir o crear un archivo XML.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
                saveFileDialog.Title = "Mover archivo XML";
                saveFileDialog.FileName = Path.GetFileName(archivoActual);

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Move(archivoActual, saveFileDialog.FileName);
                        archivoActual = saveFileDialog.FileName;
                        txtRutaArchivo.Text = archivoActual;

                        MessageBox.Show($"Archivo movido exitosamente a:\n{archivoActual}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarPropiedades(archivoActual);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al mover el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // NUEVA FUNCIONALIDAD: Agregar nueva fila
        private void btnAgregarFila_Click(object sender, EventArgs e)
        {
            if (dataTableXML == null)
            {
                MessageBox.Show("Primero debe abrir o crear un archivo XML.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataRow newRow = dataTableXML.NewRow();
                
                // Rellenar con valores por defecto o vacíos
                foreach (DataColumn column in dataTableXML.Columns)
                {
                    newRow[column] = DBNull.Value;
                }

                dataTableXML.Rows.Add(newRow);
                dataGridViewXML.FirstDisplayedScrollingRowIndex = dataTableXML.Rows.Count - 1;
                dataGridViewXML.Rows[dataTableXML.Rows.Count - 1].Selected = true;

                MessageBox.Show("Nueva fila agregada. Complete los datos y presione 'Guardar Cambios'.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar fila: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NUEVA FUNCIONALIDAD: Modificar fila seleccionada
        private void btnModificarFila_Click(object sender, EventArgs e)
        {
            if (dataTableXML == null || dataGridViewXML.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Permitir edición en el DataGridView
                dataGridViewXML.ReadOnly = false;
                dataGridViewXML.CurrentCell = dataGridViewXML.SelectedRows[0].Cells[0];
                dataGridViewXML.BeginEdit(true);

                MessageBox.Show("Puede editar la fila seleccionada. Presione 'Guardar Cambios' cuando termine.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar fila: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NUEVA FUNCIONALIDAD: Eliminar fila seleccionada
        private void btnEliminarFila_Click(object sender, EventArgs e)
        {
            if (dataTableXML == null || dataGridViewXML.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro de que desea eliminar la fila seleccionada?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridViewXML.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            dataGridViewXML.Rows.Remove(row);
                        }
                    }

                    MessageBox.Show("Fila eliminada. Presione 'Guardar Cambios' para confirmar los cambios en el archivo.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar fila: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // NUEVA FUNCIONALIDAD: Guardar cambios en el archivo XML
        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActual) || dataTableXML == null)
            {
                MessageBox.Show("No hay archivo abierto o datos para guardar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Crear un nuevo DataSet y agregar la tabla
                DataSet dataSet = new DataSet("Datos");
                
                // Clonar la estructura y datos de la tabla
                DataTable tablaCopia = dataTableXML.Copy();
                tablaCopia.TableName = "Persona";
                dataSet.Tables.Add(tablaCopia);

                // Guardar en XML
                dataSet.WriteXml(archivoActual, XmlWriteMode.IgnoreSchema);

                MessageBox.Show("Cambios guardados exitosamente en el archivo XML.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Recargar para mostrar los cambios guardados
                CargarXML(archivoActual);
                MostrarPropiedades(archivoActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar cambios: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mostrar propiedades del archivo
        private void MostrarPropiedades(string rutaArchivo)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(rutaArchivo);

                var propiedades = new List<PropiedadArchivo>
                {
                    new PropiedadArchivo { Propiedad = "Nombre", Valor = fileInfo.Name },
                    new PropiedadArchivo { Propiedad = "Ruta Completa", Valor = fileInfo.FullName },
                    new PropiedadArchivo { Propiedad = "Directorio", Valor = fileInfo.DirectoryName ?? string.Empty },
                    new PropiedadArchivo { Propiedad = "Extensión", Valor = fileInfo.Extension },
                    new PropiedadArchivo { Propiedad = "Tamaño (bytes)", Valor = fileInfo.Length.ToString() },
                    new PropiedadArchivo { Propiedad = "Tamaño (KB)", Valor = (fileInfo.Length / 1024.0).ToString("F2") },
                    new PropiedadArchivo { Propiedad = "Fecha Creación", Valor = fileInfo.CreationTime.ToString() },
                    new PropiedadArchivo { Propiedad = "Fecha Modificación", Valor = fileInfo.LastWriteTime.ToString() },
                    new PropiedadArchivo { Propiedad = "Fecha Acceso", Valor = fileInfo.LastAccessTime.ToString() },
                    new PropiedadArchivo { Propiedad = "Solo Lectura", Valor = fileInfo.IsReadOnly.ToString() },
                    new PropiedadArchivo { Propiedad = "Atributos", Valor = fileInfo.Attributes.ToString() }
                };

                dataGridViewPropiedades.DataSource = propiedades;
                dataGridViewPropiedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar propiedades: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clase auxiliar para mostrar propiedades
        private class PropiedadArchivo
        {
            public string Propiedad { get; set; } = string.Empty;
            public string Valor { get; set; } = string.Empty;
        }
    }
}

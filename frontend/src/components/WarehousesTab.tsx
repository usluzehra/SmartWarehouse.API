import { useState, useEffect } from 'react'
import {
  Box,
  Button,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Typography,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import EditIcon from '@mui/icons-material/Edit'
import DeleteIcon from '@mui/icons-material/Delete'
import { get, post } from '../api'
import type { Warehouse } from '../types'

interface Props {
  companyId: string
  onRefresh: () => void
}

export function WarehousesTab({ companyId, onRefresh }: Props) {
  const [data, setData] = useState<Warehouse[]>([])
  const [loading, setLoading] = useState(false)
  const [modalOpen, setModalOpen] = useState(false)
  const [editItem, setEditItem] = useState<Warehouse | null>(null)
  const [form, setForm] = useState({ name: '', code: '', address: '' })
  const [deleteModal, setDeleteModal] = useState<Warehouse | null>(null)

  const load = () => {
    if (!companyId) return
    setLoading(true)
    get<Warehouse[]>(`/Warehouses/by-company/${companyId}`)
      .then(setData)
      .catch(() => setData([]))
      .finally(() => setLoading(false))
  }

  useEffect(() => {
    load()
  }, [companyId])

  const openAdd = () => {
    setEditItem(null)
    setForm({ name: '', code: '', address: '' })
    setModalOpen(true)
  }

  const openEdit = (w: Warehouse) => {
    setEditItem(w)
    setForm({ name: w.name, code: w.code, address: w.address || '' })
    setModalOpen(true)
  }

  const handleSave = async () => {
    try {
      if (editItem) {
        await post('/Warehouses/update', { id: editItem.id, companyId, ...form })
      } else {
        await post('/Warehouses/create', { companyId, ...form })
      }
      setModalOpen(false)
      onRefresh()
      load()
    } catch (e: unknown) {
      alert((e as Error).message)
    }
  }

  const handleDelete = async () => {
    if (!deleteModal) return
    try {
      await post('/Warehouses/delete', { id: deleteModal.id, companyId })
      setDeleteModal(null)
      onRefresh()
      load()
    } catch (e: unknown) {
      alert((e as Error).message)
    }
  }

  return (
    <Box>
      <Box sx={{ mb: 2 }}>
        <Button variant="contained" startIcon={<AddIcon />} onClick={openAdd}>
          Depo Ekle
        </Button>
      </Box>
      <TableContainer>
        <Table>
          <TableHead>
            <TableRow sx={{ bgcolor: 'primary.main' }}>
              <TableCell sx={{ color: 'white' }}>Kod</TableCell>
              <TableCell sx={{ color: 'white' }}>Ad</TableCell>
              <TableCell sx={{ color: 'white' }}>Adres</TableCell>
              <TableCell sx={{ color: 'white' }} align="right">İşlem</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {loading ? (
              <TableRow><TableCell colSpan={4}>Yükleniyor...</TableCell></TableRow>
            ) : (
              data.map((row) => (
                <TableRow key={row.id}>
                  <TableCell>{row.code}</TableCell>
                  <TableCell>{row.name}</TableCell>
                  <TableCell>{row.address || '-'}</TableCell>
                  <TableCell align="right">
                    <IconButton size="small" onClick={() => openEdit(row)}><EditIcon /></IconButton>
                    <IconButton size="small" color="error" onClick={() => setDeleteModal(row)}><DeleteIcon /></IconButton>
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>

      <Dialog open={modalOpen} onClose={() => setModalOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>{editItem ? 'Depo Düzenle' : 'Yeni Depo'}</DialogTitle>
        <DialogContent>
          <TextField fullWidth label="Ad" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} margin="dense" />
          <TextField fullWidth label="Kod" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} margin="dense" />
          <TextField fullWidth label="Adres" value={form.address} onChange={(e) => setForm({ ...form, address: e.target.value })} margin="dense" multiline />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setModalOpen(false)}>İptal</Button>
          <Button variant="contained" onClick={handleSave}>Kaydet</Button>
        </DialogActions>
      </Dialog>

      <Dialog open={!!deleteModal} onClose={() => setDeleteModal(null)}>
        <DialogTitle>Silme Onayı</DialogTitle>
        <DialogContent>
          <Typography>"{deleteModal?.name}" deposu silinecek. Emin misiniz?</Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDeleteModal(null)}>İptal</Button>
          <Button color="error" variant="contained" onClick={handleDelete}>Sil</Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}

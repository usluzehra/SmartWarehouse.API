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
  FormControl,
  InputLabel,
  Select,
  MenuItem,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import EditIcon from '@mui/icons-material/Edit'
import DeleteIcon from '@mui/icons-material/Delete'
import { get, post } from '../api'
import type { Shelf, Warehouse } from '../types'

interface Props {
  companyId: string
  onRefresh: () => void
}

export function ShelvesTab({ companyId, onRefresh }: Props) {
  const [data, setData] = useState<Shelf[]>([])
  const [warehouses, setWarehouses] = useState<Warehouse[]>([])
  const [loading, setLoading] = useState(false)
  const [modalOpen, setModalOpen] = useState(false)
  const [editItem, setEditItem] = useState<Shelf | null>(null)
  const [form, setForm] = useState({ warehouseId: 0, code: '', zoneName: '' })
  const [deleteModal, setDeleteModal] = useState<Shelf | null>(null)

  const load = () => {
    if (!companyId) return
    setLoading(true)
    Promise.all([
      get<Shelf[]>(`/Shelves/by-company/${companyId}`),
      get<Warehouse[]>(`/Warehouses/by-company/${companyId}`),
    ])
      .then(([shelves, wh]) => {
        setData(shelves)
        setWarehouses(wh)
        if (wh.length > 0 && form.warehouseId === 0) setForm((f) => ({ ...f, warehouseId: wh[0].id }))
      })
      .catch(() => setData([]))
      .finally(() => setLoading(false))
  }

  useEffect(() => {
    load()
  }, [companyId])

  const openAdd = () => {
    setEditItem(null)
    setForm({ warehouseId: warehouses[0]?.id ?? 0, code: '', zoneName: '' })
    setModalOpen(true)
  }

  const openEdit = (s: Shelf) => {
    setEditItem(s)
    setForm({ warehouseId: s.warehouseId, code: s.code, zoneName: s.zoneName })
    setModalOpen(true)
  }

  const handleSave = async () => {
    try {
      if (editItem) {
        await post('/Shelves/update', { id: editItem.id, companyId, ...form })
      } else {
        await post('/Shelves/create', { companyId, ...form })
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
      await post('/Shelves/delete', { id: deleteModal.id, companyId })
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
          Raf / Bölge Ekle
        </Button>
      </Box>
      <TableContainer>
        <Table>
          <TableHead>
            <TableRow sx={{ bgcolor: 'primary.main' }}>
              <TableCell sx={{ color: 'white' }}>Depo</TableCell>
              <TableCell sx={{ color: 'white' }}>Raf Kodu</TableCell>
              <TableCell sx={{ color: 'white' }}>Bölge</TableCell>
              <TableCell sx={{ color: 'white' }} align="right">İşlem</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {loading ? (
              <TableRow><TableCell colSpan={4}>Yükleniyor...</TableCell></TableRow>
            ) : (
              data.map((row) => (
                <TableRow key={row.id}>
                  <TableCell>{row.warehouseName}</TableCell>
                  <TableCell>{row.code}</TableCell>
                  <TableCell>{row.zoneName}</TableCell>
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
        <DialogTitle>{editItem ? 'Raf Düzenle' : 'Yeni Raf / Bölge'}</DialogTitle>
        <DialogContent>
          <FormControl fullWidth margin="dense">
            <InputLabel>Depo</InputLabel>
            <Select
              value={form.warehouseId}
              label="Depo"
              onChange={(e) => setForm({ ...form, warehouseId: Number(e.target.value) })}
            >
              {warehouses.map((w) => (
                <MenuItem key={w.id} value={w.id}>{w.name}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField fullWidth label="Raf Kodu" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} margin="dense" />
          <TextField fullWidth label="Bölge Adı" value={form.zoneName} onChange={(e) => setForm({ ...form, zoneName: e.target.value })} margin="dense" />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setModalOpen(false)}>İptal</Button>
          <Button variant="contained" onClick={handleSave}>Kaydet</Button>
        </DialogActions>
      </Dialog>

      <Dialog open={!!deleteModal} onClose={() => setDeleteModal(null)}>
        <DialogTitle>Silme Onayı</DialogTitle>
        <DialogContent>
          <Typography>"{deleteModal?.code}" rafı silinecek. Emin misiniz?</Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDeleteModal(null)}>İptal</Button>
          <Button color="error" variant="contained" onClick={handleDelete}>Sil</Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}

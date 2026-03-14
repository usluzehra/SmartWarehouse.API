import { useState, useEffect } from 'react'
import {
  Box,
  Container,
  Paper,
  TextField,
  Tabs,
  Tab,
  Typography,
  InputAdornment,
} from '@mui/material'
import BusinessIcon from '@mui/icons-material/Business'
import { SummaryCards } from './components/SummaryCards'
import { ProductsTab } from './components/ProductsTab'
import { WarehousesTab } from './components/WarehousesTab'
import { ShelvesTab } from './components/ShelvesTab'
import { StockMovementsTab } from './components/StockMovementsTab'
import { StockBalancesTab } from './components/StockBalancesTab'

const STORAGE_KEY = 'akilli-depo-companyId'

function App() {
  const [companyId, setCompanyId] = useState(() => {
    try {
      return localStorage.getItem(STORAGE_KEY) || 'COMP001'
    } catch {
      return 'COMP001'
    }
  })
  const [tab, setTab] = useState(0)
  const [refresh, setRefresh] = useState(0)
  const [selectedProductIdForMovement, setSelectedProductIdForMovement] = useState<number | null>(null)

  useEffect(() => {
    try {
      if (companyId.trim()) localStorage.setItem(STORAGE_KEY, companyId.trim())
    } catch {
      /* ignore */
    }
  }, [companyId])

  return (
    <Box sx={{ minHeight: '100vh', bgcolor: 'background.default', py: 3 }}>
        <Container maxWidth="xl">
          <Paper sx={{ p: 3, mb: 3 }}>
            <Box sx={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 2 }}>
              <Typography variant="h4" color="primary" fontWeight={700}>
                Akıllı Depo Yönetimi
              </Typography>
              <TextField
                label="Şirket ID"
                placeholder="COMP001"
                value={companyId}
                onChange={(e) => setCompanyId(e.target.value)}
                size="small"
                sx={{ minWidth: 220 }}
                InputProps={{
                  startAdornment: (
                    <InputAdornment position="start">
                      <BusinessIcon color="primary" fontSize="small" />
                    </InputAdornment>
                  ),
                }}
              />
            </Box>
          </Paper>

          <SummaryCards companyId={companyId} refresh={refresh} />

          <Paper sx={{ mt: 3 }}>
            <Tabs value={tab} onChange={(_, v) => setTab(v)} sx={{ borderBottom: 1, borderColor: 'divider', px: 2 }}>
              <Tab label="Ürünler" />
              <Tab label="Depolar" />
              <Tab label="Raf / Bölge" />
              <Tab label="Stok Hareketleri" />
              <Tab label="Mevcut Stok" />
            </Tabs>
            <Box sx={{ p: 3 }}>
              {tab === 0 && (
                <ProductsTab
                  companyId={companyId}
                  refresh={refresh}
                  onRefresh={() => setRefresh((r) => r + 1)}
                  onOpenStockMovement={(productId) => {
                    setSelectedProductIdForMovement(productId)
                    setTab(3)
                  }}
                />
              )}
              {tab === 1 && <WarehousesTab companyId={companyId} onRefresh={() => setRefresh((r) => r + 1)} />}
              {tab === 2 && <ShelvesTab companyId={companyId} onRefresh={() => setRefresh((r) => r + 1)} />}
              {tab === 3 && (
                <StockMovementsTab
                  companyId={companyId}
                  onRefresh={() => setRefresh((r) => r + 1)}
                  initialProductId={selectedProductIdForMovement}
                  onClearInitialProductId={() => setSelectedProductIdForMovement(null)}
                />
              )}
              {tab === 4 && <StockBalancesTab companyId={companyId} onRefresh={() => setRefresh((r) => r + 1)} />}
            </Box>
          </Paper>
        </Container>
      </Box>
  )
}

export default App

import { Component, type ErrorInfo, type ReactNode } from 'react'
import { Box, Typography, Button, Paper } from '@mui/material'

interface Props {
  children: ReactNode
}

interface State {
  hasError: boolean
  error: Error | null
}

export class ErrorBoundary extends Component<Props, State> {
  state: State = { hasError: false, error: null }

  static getDerivedStateFromError(error: Error): State {
    return { hasError: true, error }
  }

  componentDidCatch(error: Error, info: ErrorInfo) {
    console.error('ErrorBoundary:', error, info)
  }

  render() {
    if (this.state.hasError && this.state.error) {
      return (
        <Box sx={{ p: 3, minHeight: '100vh', bgcolor: '#e3f2fd', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
          <Paper sx={{ p: 4, maxWidth: 600 }}>
            <Typography variant="h5" color="error" gutterBottom>
              Bir hata oluştu
            </Typography>
            <Typography variant="body1" sx={{ mb: 2, fontFamily: 'monospace', fontSize: 14 }}>
              {this.state.error.message}
            </Typography>
            <Button variant="contained" onClick={() => this.setState({ hasError: false, error: null })}>
              Tekrar dene
            </Button>
          </Paper>
        </Box>
      )
    }
    return this.props.children
  }
}

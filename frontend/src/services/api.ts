import axios from 'axios';
import { Tank, TankDetail, ApiResponse, UpdateTankLevelRequest } from '../types/Tank';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'https://localhost:7160/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const tankApi = {
  // Get all tanks
  getAllTanks: async (includeInactive = false): Promise<ApiResponse<Tank[]>> => {
    const response = await api.get<ApiResponse<Tank[]>>(`/tanks?includeInactive=${includeInactive}`);
    return response.data;
  },

  // Get critical tanks
  getCriticalTanks: async (includeWarning = true): Promise<ApiResponse<Tank[]>> => {
    const response = await api.get<ApiResponse<Tank[]>>(`/tanks/critical?includeWarning=${includeWarning}`);
    return response.data;
  },

  // Get tank detail
  getTankDetail: async (
    id: number, 
    includeHistory = false, 
    lastNReadings?: number
  ): Promise<ApiResponse<TankDetail>> => {
    let url = `/tanks/${id}?includeHistory=${includeHistory}`;
    if (lastNReadings) {
      url += `&lastNReadings=${lastNReadings}`;
    }
    const response = await api.get<ApiResponse<TankDetail>>(url);
    return response.data;
  },

  // Update tank level
  updateTankLevel: async (request: UpdateTankLevelRequest): Promise<ApiResponse<Tank>> => {
    const response = await api.put<ApiResponse<Tank>>('/tanks/level', request);
    return response.data;
  },

  // Bulk update tank levels
  bulkUpdateTankLevels: async (updates: UpdateTankLevelRequest[]): Promise<ApiResponse<Tank[]>> => {
    const response = await api.put<ApiResponse<Tank[]>>('/tanks/levels/bulk', { tankUpdates: updates });
    return response.data;
  },
};

export default api;
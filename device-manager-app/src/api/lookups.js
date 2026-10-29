import apiClient from './client'

export const lookupApi = 
{
    async getItDepartments() {
        const { data } = await apiClient.get('/itdepartments')
        return data
    },

    async getDepartments() {
        const { data } = await apiClient.get('/departments')
        return data
    },

    async getCategories() {
        const { data } = await apiClient.get('/categories')
        return data
    },

    async getOperatingSystems() {
        const { data } = await apiClient.get('/operatingsystems')
        return data
    }
}
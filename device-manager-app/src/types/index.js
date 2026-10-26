/**
 * @typedef {Object} Device
 * @property {number} id
 * @property {string} hostname
 * @property {string} serialNumber
 * @property {string} status - Se DEVICE_STATUSES i constants/deviceStatus.js (fx Aktiv, Til_Refurb)
 * @property {string} category - PC, Mac, Phone, Tablet, iPad
 * @property {string} [modelName]
 * @property {string} [os]
 * @property {string} [auid]
 * @property {string} [name]
 * @property {string} [userEmail]
 * @property {string} [department]
 * @property {string} [imei]
 * @property {string} [comment]
 * @property {string} [itDept]
 * @property {string} [modifier]
 * @property {string} [userActive]
 * @property {string} [deviceActive]
 * @property {string} [userLogon]
 * @property {string} [deviceLogon]
 * @property {string} [registration]
 * @property {string} [bssDate]
 * @property {string} [warranty]
 */

/**
 * @typedef {Object} ApiKey
 * @property {number} id
 * @property {string} keyPrefix
 * @property {string} keyHash
 * @property {number} roleId
 * @property {string} [description]
 * @property {string} createdAt
 * @property {string} [expiresAt]
 * @property {boolean} isActive
 */

/**
 * @typedef {Object} Setting
 * @property {number} id
 * @property {string} key
 * @property {string} value
 * @property {string} [description]
 */

/**
 * @typedef {Object} PagedResult
 * @property {Array} items
 * @property {number} page
 * @property {number} pageSize
 * @property {number} totalCount
 * @property {number} totalPages
 */

export {}
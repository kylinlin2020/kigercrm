<script setup lang="ts">
import type { ConfigCreateDto, ConfigListItemDto, ConfigUpdateDto } from '@/api'
import { XhButton, XhButtonLabel, XhFieldControl, XhFieldLabel, XhFieldRoot } from '@xihan-ui/vue'
import { computed, onMounted, ref } from 'vue'
import { configApi, ConfigDataType, ConfigType, createPageRequest, EnableStatus } from '@/api'
import { XInput } from '~/components'
import { toast } from '~/composables'
import { usePermission } from '~/hooks'

defineOptions({ name: 'CrmProspectingProviderCredentials' })

const { hasPermission } = usePermission()
const canManage = computed(() => hasPermission('crm_prospecting_data.execute'))

interface ProviderCredential {
  code: string
  name: string
  description: string
  configKey: string
  configured: boolean
  value: string
  inputPlaceholder?: string
  record?: ConfigListItemDto
}

const definitions = [
  { code: 'serper', name: 'Serper / Google Search', description: 'Google 搜索结果 API，按套餐/调用量计费' },
  { code: 'brave', name: 'Brave Search', description: 'Brave Search API Token' },
  { code: 'serpapi', name: 'SerpApi', description: 'Google 搜索 API Key，可能产生调用费用' },
  { code: 'google_places', name: 'Google Places', description: 'Google Maps Platform API Key，需启用计费与 Places API' },
  { code: 'open_fda_510k', name: 'openFDA 510(k)', description: '美国 FDA 医疗器械 510(k) 数据 API Key（可选；仅医疗器械行业活动调用）' },
  { code: 'sam_gov', name: 'SAM.gov', description: '美国联邦采购机会 API Key' },
  { code: 'un_comtrade', name: 'UN Comtrade', description: '贸易统计 API subscription key；公共预览接口可不填 Key' },
  { code: 'us_census', name: 'US Census Trade', description: '美国 Census API Key（免费申请）' },
  { code: 'apollo', name: 'Apollo.io', description: '商业联系人数据 API Key，需确认套餐与隐私条款' },
  { code: 'people_data_labs', name: 'People Data Labs', description: '企业/人员数据 API Key，需确认额度与隐私条款' },
  { code: 'sec_edgar', name: 'SEC EDGAR', description: '美国 SEC 官方公司目录；需填写系统名称 + 联系邮箱作为 Fair Access User-Agent，不是 API Key', configKeySuffix: 'UserAgent', inputPlaceholder: '例如：KigerCRM admin@example.com' },
  { code: 'hunter', name: 'Hunter.io', description: 'Hunter Discover 企业发现 API Key；仅发现企业，不获取联系人邮箱或自动外联' },
  { code: 'open_corporates', name: 'OpenCorporates', description: '企业登记聚合 API Key / 许可凭证' },
  { code: 'kvk', name: 'Netherlands KVK', description: '荷兰商会企业登记 API Key / 订阅凭证' },
  { code: 'companies_house', name: 'UK Companies House', description: '英国公司注册处 API Key（HTTP Basic 用户名凭证）' },
  { code: 'mexico_denue', name: 'Mexico INEGI DENUE', description: '墨西哥 INEGI 官方企业名录 Token（URL 路径凭证；租户加密保存）' },
  { code: 'fmcsa_qcmobile', name: 'US FMCSA QCMobile', description: '美国承运商登记查询 WebKey（租户加密保存；只用于美国承运商数据检索）', configKeySuffix: 'WebKey', inputPlaceholder: '输入 FMCSA WebKey' },
] as const

const loading = ref(false)
const saving = ref(false)
const credentials = ref<ProviderCredential[]>([])

async function load() {
  loading.value = true
  try {
    const page = await configApi.page({
      ...createPageRequest({ page: { pageIndex: 1, pageSize: 200 } }),
      configGroup: 'CRM_PROSPECTING_PROVIDER',
      isEncrypted: true,
    })
    const rows = (page as unknown as { items?: ConfigListItemDto[], data?: ConfigListItemDto[] }).items
      ?? (page as unknown as { data?: ConfigListItemDto[] }).data
      ?? []
    credentials.value = definitions.map((item) => {
      const configKey = `CRM.Prospecting.Provider.${item.code}.${'configKeySuffix' in item ? item.configKeySuffix : 'ApiKey'}`
      const record = rows.find(row => row.configKey === configKey)
      return {
        ...item,
        configKey,
        configured: Boolean(record?.hasCurrentValue),
        value: '',
        record,
      }
    })
  }
  catch (error) {
    toast.danger((error as Error)?.message || '加载数据源凭证状态失败')
  }
  finally {
    loading.value = false
  }
}

async function save(item: ProviderCredential) {
  if (!canManage.value)
    return
  if (!item.value.trim()) {
    toast.warning('请先输入 Key；如需清除已保存的 Key，请使用“清除凭证”')
    return
  }
  saving.value = true
  try {
    if (item.record) {
      const input: ConfigUpdateDto = {
        basicId: item.record.basicId,
        configName: item.name,
        configGroup: 'CRM_PROSPECTING_PROVIDER',
        configType: ConfigType.Tenant,
        configValue: item.value.trim(),
        dataType: ConfigDataType.String,
        isEncrypted: true,
        sort: 500,
      }
      await configApi.update(input)
      if (item.record.status !== EnableStatus.Enabled) {
        await configApi.updateStatus({ basicId: item.record.basicId, status: EnableStatus.Enabled, remark: '启用获客数据源凭证配置值' })
      }
    }
    else {
      const input: ConfigCreateDto = {
        configKey: item.configKey,
        configName: item.name,
        configGroup: 'CRM_PROSPECTING_PROVIDER',
        configType: ConfigType.Tenant,
        configValue: item.value.trim(),
        dataType: ConfigDataType.String,
        isEncrypted: true,
        sort: 500,
        status: EnableStatus.Enabled,
      }
      await configApi.create(input)
    }
    item.value = ''
    toast.success(`${item.name} 凭证已加密保存；是否执行数据源仍由部署开关和获客策略控制。`)
    await load()
  }
  catch (error) {
    toast.danger((error as Error)?.message || '保存数据源凭证失败')
  }
  finally {
    saving.value = false
  }
}

async function clear(item: ProviderCredential) {
  if (!canManage.value)
    return
  if (!item.record) {
    return
  }
  saving.value = true
  try {
    // 服务端单事务完成"删除 + 写空值墓碑"，避免两步之间失败导致平台兜底凭证复活。
    const tombstone: ConfigCreateDto = {
      configKey: item.configKey,
      configName: item.name,
      configGroup: 'CRM_PROSPECTING_PROVIDER',
      configType: ConfigType.Tenant,
      configValue: null,
      dataType: ConfigDataType.String,
      isEncrypted: true,
      sort: 500,
      status: EnableStatus.Enabled,
      remark: 'Tenant explicitly cleared this provider credential',
    }
    await configApi.clearTenant(item.record.basicId, tombstone)
    item.value = ''
    toast.success(`${item.name} 凭证已清除`)
    await load()
  }
  catch (error) {
    toast.danger((error as Error)?.message || '清除凭证失败')
    await load()
  }
  finally {
    saving.value = false
  }
}

onMounted(load)
</script>

<template>
  <section class="panel provider-credentials">
    <header class="section-header">
      <div>
        <h2>数据源 API 凭证</h2>
        <p>统一录入需要 Key / Token 的数据源凭证。密钥加密保存，读取时只返回配置状态。</p>
      </div>
      <XhButton variant="subtle" :disabled="loading" @click="load">
        <XhButtonLabel>{{ loading ? '加载中…' : '刷新状态' }}</XhButtonLabel>
      </XhButton>
    </header>
    <div class="credential-security-note">
      <strong>安全提示：</strong>保存后不会再次显示完整 Key；留空不会覆盖已有值。保存凭证不会自动启用数据源，也不会自动发起付费调用。
    </div>
    <div class="credential-grid">
      <article v-for="item in credentials" :key="item.code" class="credential-row">
        <div class="credential-info">
          <strong>{{ item.name }}</strong>
          <small>{{ item.description }}</small>
          <span class="credential-state" :class="{ configured: item.configured }">
            {{ item.configured ? '凭证已保存' : '尚未配置' }}
          </span>
        </div>
        <div class="credential-actions">
          <XhFieldRoot class="credential-input">
            <XhFieldLabel class="sr-only">
              {{ `${item.name} 凭证` }}
            </XhFieldLabel>
            <XhFieldControl>
              <XInput
                v-model:value="item.value"
                type="password"
                autocomplete="new-password"
                :spellcheck="false"
                :placeholder="item.configured ? '已配置；输入新值可轮换' : (item.inputPlaceholder || '输入 API Key / Token')"
                :aria-label="`${item.name} 凭证`"
              />
            </XhFieldControl>
          </XhFieldRoot>
          <XhButton variant="outline" :disabled="!canManage || saving || !item.value.trim()" @click="save(item)">
            <XhButtonLabel>保存</XhButtonLabel>
          </XhButton>
          <XhButton v-if="item.configured" variant="subtle" tone="danger" :disabled="!canManage || saving" @click="clear(item)">
            <XhButtonLabel>清除</XhButtonLabel>
          </XhButton>
        </div>
      </article>
    </div>
  </section>
</template>

<style scoped>
.provider-credentials {
  margin-bottom: 1rem;
}
.credential-security-note {
  margin: 0.75rem 0 1rem;
  padding: 0.75rem 1rem;
  border-radius: var(--radius);
  background: hsl(var(--muted));
  font-size: 0.875rem;
}
.credential-grid {
  display: grid;
  gap: 0.75rem;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
}
.credential-row {
  min-width: 0;
  padding: 0.85rem;
  border: 1px solid hsl(var(--border));
  border-radius: var(--radius);
}
.credential-info {
  display: grid;
  gap: 0.25rem;
  margin-bottom: 0.65rem;
}
.credential-info small {
  color: hsl(var(--muted-foreground));
}
.credential-state {
  font-size: 0.75rem;
  color: hsl(var(--warning));
}
.credential-state.configured {
  color: hsl(var(--success));
}
.credential-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.4rem;
  align-items: center;
}
.credential-input {
  flex: 1 1 180px;
  min-width: 0;
}
</style>
